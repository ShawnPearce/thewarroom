using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TheWarRoomAPI.Data;
using TheWarRoomAPI.DTOs;
using TheWarRoomAPI.Models;
using TheWarRoomAPI.Services;

namespace TheWarRoomAPI.Tests
{
    // The marker's sign-in: added to the demo team when the API starts, and kept in step with its setting
    public class ProfessorAccountTests : IDisposable
    {
        private const string Password = "Professor";

        private readonly TestDatabase _database = new TestDatabase();
        private readonly TestClock _clock = new TestClock(new DateTimeOffset(2026, 9, 1, 12, 0, 0, TimeSpan.Zero));
        private readonly PasswordHasher<User> _passwordHasher = new PasswordHasher<User>();

        public void Dispose()
        {
            _database.Dispose();
        }

        // The demo team as far as these tests need it: the team and its own head coach
        private int AddDemoTeam()
        {
            using var context = _database.CreateContext();

            var team = new Team { Name = "Lakeshore Lions", CreatedAt = _clock.GetUtcNow().UtcDateTime };
            context.Users.Add(new User
            {
                Team = team,
                Email = ProfessorAccount.DemoHeadCoachEmail,
                PasswordHash = "not-used",
                FirstName = "Marcus",
                LastName = "Bennett",
                Role = UserRole.HeadCoach,
                CreatedAt = _clock.GetUtcNow().UtcDateTime
            });
            context.SaveChanges();

            return team.Id;
        }

        // What Program does at startup, with the value of the Seed:ProfessorPassword setting
        private void Apply(string? password)
        {
            using var context = _database.CreateContext();
            ProfessorAccount.Apply(context, _passwordHasher, password, _clock);
        }

        private async Task<LoginResultDto?> SignInAsync(string login, string password)
        {
            using var context = _database.CreateContext();
            var auth = new AuthService(context, _passwordHasher, _clock);
            return await auth.LoginAsync(new LoginDto { Email = login, Password = password });
        }

        [Fact]
        public async Task Apply_AddsAHeadCoachToTheDemoTeam()
        {
            int teamId = AddDemoTeam();

            Apply(Password);

            using var context = _database.CreateContext();
            var account = await context.Users.SingleAsync(u => u.Email == ProfessorAccount.Login);

            Assert.Equal(teamId, account.TeamId);
            Assert.Equal(UserRole.HeadCoach, account.Role);
            Assert.True(account.CanPublishPlaybook);
            Assert.True(account.CanEditDepthChart);
            Assert.True(account.CanRecordAttendance);
            Assert.True(account.IsActive);
            Assert.False(account.MustChangePassword);   // the marker is not sent to the change-password page
        }

        [Fact]
        public async Task TheAccount_SignsInWithItsUserNameAsAHeadCoach()
        {
            AddDemoTeam();
            Apply(Password);

            var result = await SignInAsync("Professor", Password);

            Assert.NotNull(result);
            Assert.Equal(UserRole.HeadCoach, result!.Role);
            Assert.Equal("Lakeshore Lions", result.TeamName);

            // The name is compared the way email addresses are: upper and lower case do not matter
            Assert.NotNull(await SignInAsync("professor", Password));

            // The password is still checked exactly
            Assert.Null(await SignInAsync("Professor", "professor"));
        }

        [Fact]
        public async Task Apply_ASecondTime_AddsNothingMore()
        {
            AddDemoTeam();

            Apply(Password);
            Apply(Password);

            using var context = _database.CreateContext();
            Assert.Equal(1, await context.Users.CountAsync(u => u.Email == ProfessorAccount.Login));
            Assert.Equal(2, await context.Users.CountAsync());   // the demo head coach and the marker
        }

        [Fact]
        public async Task Apply_WithoutTheDemoTeam_AddsNothing()
        {
            // A database that has no demo team, like a site where only real teams have registered
            Apply(Password);

            using var context = _database.CreateContext();
            Assert.Equal(0, await context.Users.CountAsync());
        }

        [Fact]
        public async Task Apply_WithoutAPassword_AddsNothing()
        {
            AddDemoTeam();

            Apply(null);
            Apply("   ");

            using var context = _database.CreateContext();
            Assert.Equal(0, await context.Users.CountAsync(u => u.Email == ProfessorAccount.Login));
        }

        [Fact]
        public async Task TakingThePasswordAway_SwitchesTheAccountOff()
        {
            AddDemoTeam();
            Apply(Password);
            var signedIn = await SignInAsync("Professor", Password);

            Apply(null);

            using (var context = _database.CreateContext())
            {
                var account = await context.Users.SingleAsync(u => u.Email == ProfessorAccount.Login);
                Assert.False(account.IsActive);

                // The sign-in that was open has ended
                var session = await context.LoginSessions.SingleAsync(s => s.Token == signedIn!.SessionToken);
                Assert.NotNull(session.EndedAt);
            }

            await Assert.ThrowsAsync<ForbiddenException>(() => SignInAsync("Professor", Password));
        }

        [Fact]
        public async Task PuttingThePasswordBack_SwitchesTheAccountOnAgain()
        {
            AddDemoTeam();
            Apply(Password);
            Apply(null);

            Apply(Password);

            Assert.NotNull(await SignInAsync("Professor", Password));

            using var context = _database.CreateContext();
            Assert.Equal(1, await context.Users.CountAsync(u => u.Email == ProfessorAccount.Login));
        }

        [Fact]
        public async Task APasswordChangedOnTheSite_GoesBackToTheSetting()
        {
            AddDemoTeam();
            Apply(Password);

            // Somebody signs in and changes the password
            var signedIn = await SignInAsync("Professor", Password);
            using (var context = _database.CreateContext())
            {
                var auth = new AuthService(context, _passwordHasher, _clock);
                var currentUser = await auth.ResolveCurrentUserAsync(signedIn!.UserId, signedIn.SessionToken);
                await auth.ChangePasswordAsync(currentUser!, new ChangePasswordDto { CurrentPassword = Password, NewPassword = "Changed-By-Someone-1" });
            }
            Assert.Null(await SignInAsync("Professor", Password));

            Apply(Password);   // the API starts again

            Assert.NotNull(await SignInAsync("Professor", Password));
            Assert.Null(await SignInAsync("Professor", "Changed-By-Someone-1"));
        }

        [Fact]
        public async Task ADifferentSetting_ChangesThePassword()
        {
            AddDemoTeam();
            Apply(Password);

            Apply("A-Longer-Password-2");

            Assert.Null(await SignInAsync("Professor", Password));
            Assert.NotNull(await SignInAsync("Professor", "A-Longer-Password-2"));
        }
    }
}
