using Microsoft.AspNetCore.Identity;
using TheWarRoomAPI.Models;

namespace TheWarRoomAPI.Data
{
    // The sign-in for the person who marks the project: a head coach account on the main demo team,
    // so that every page can be opened.
    //
    // It is kept in step with the "Seed:ProfessorPassword" setting each time the API starts (see Program).
    // While the setting has a value the account exists and has that password; when the value is taken away
    // the account is switched off. Unlike DbSeeder, this also works on a database that already has data.
    //
    // A team normally has one head coach (see UserService). This account is the one exception.
    public static class ProfessorAccount
    {
        // What is typed in the sign-in box. It is a user name, not an email address.
        public const string Login = "Professor";

        // The demo team's own head coach (see DbSeeder). The account is added to that coach's team.
        public const string DemoHeadCoachEmail = "coach.bennett@lakeshorelions.example";

        public static void Apply(AppDbContext context, IPasswordHasher<User> passwordHasher, string? password, TimeProvider clock)
        {
            var account = context.Users.FirstOrDefault(u => u.Email == Login);

            // Business rule: without a password in the settings nobody signs in with this account.
            // It is deactivated instead of deleted, like every account, so its history stays intact.
            if (string.IsNullOrWhiteSpace(password))
            {
                if (account != null && account.IsActive)
                {
                    account.IsActive = false;

                    // Its open sign-ins end as well, the same as when a head coach deactivates an account
                    var openSessions = context.LoginSessions
                        .Where(s => s.UserId == account.Id && s.EndedAt == null)
                        .ToList();
                    foreach (var session in openSessions)
                    {
                        session.EndedAt = session.LastSeenAt;
                    }

                    context.SaveChanges();
                }

                return;
            }

            if (account == null)
            {
                // Business rule: the account belongs to the demo team. A database without it gets no account.
                var demoHeadCoach = context.Users.FirstOrDefault(u => u.Email == DemoHeadCoachEmail);
                if (demoHeadCoach == null)
                {
                    return;
                }

                account = new User
                {
                    TeamId = demoHeadCoach.TeamId,
                    Email = Login,
                    FirstName = "Course",
                    LastName = "Professor",
                    CreatedAt = clock.GetUtcNow().UtcDateTime
                };
                context.Users.Add(account);
            }

            // The same rights as the team's own head coach
            account.Role = UserRole.HeadCoach;
            account.CoordinatorUnit = null;
            account.CanPublishPlaybook = true;
            account.CanEditDepthChart = true;
            account.CanRecordAttendance = true;
            account.MustChangePassword = false;
            account.IsActive = true;

            // Business rule: the setting decides the password. One that was changed on the site
            // goes back to the setting's value the next time the API starts.
            bool passwordIsCurrent = !string.IsNullOrEmpty(account.PasswordHash)
                && passwordHasher.VerifyHashedPassword(account, account.PasswordHash, password) != PasswordVerificationResult.Failed;
            if (!passwordIsCurrent)
            {
                account.PasswordHash = passwordHasher.HashPassword(account, password);
            }

            context.SaveChanges();   // writes nothing when the account is already as it should be
        }
    }
}
