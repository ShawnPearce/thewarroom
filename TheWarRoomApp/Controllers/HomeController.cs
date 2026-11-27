using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TheWarRoomApp.Infrastructure;
using TheWarRoomApp.Models;

namespace TheWarRoomApp.Controllers
{
    // The landing page, the dashboard a signed-in user starts on, the guide, and the privacy and error pages
    public class HomeController : WarRoomController
    {
        private readonly HttpClient _client;

        public HomeController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("WarRoomAPI");
        }

        // GET: /
        [AllowAnonymous]
        public IActionResult Index()
        {
            // A signed-in user goes straight to their dashboard
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction(nameof(Dashboard));
            }

            return View();   // public landing page
        }

        // GET: Home/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var response = await _client.GetAsync("api/Auth/me");
            if (!response.IsSuccessStatusCode)
            {
                return await ApiFailureAsync(response);
            }

            var model = new DashboardViewModel
            {
                Me = (await response.Content.ReadFromJsonAsync<CurrentUserDto>())!
            };

            // This week's depth chart. 404 only means the team has not made one yet.
            var chartResponse = await _client.GetAsync("api/DepthChart/current");
            if (chartResponse.IsSuccessStatusCode)
            {
                var chart = await chartResponse.Content.ReadFromJsonAsync<DepthChartDto>();
                model.Week = chart!.Week;

                // A player sees where they stand this week
                if (model.Me.Role == UserRole.Player)
                {
                    var mineResponse = await _client.GetAsync($"api/DepthChart/weeks/{chart.Week.Id}/my");
                    if (mineResponse.IsSuccessStatusCode)
                    {
                        model.MyPlacements = (await mineResponse.Content.ReadFromJsonAsync<List<MyPlacementDto>>())!;
                    }
                }
            }

            // The next three events from today onwards
            var today = DateOnly.FromDateTime(DateTime.Today);
            var eventsResponse = await _client.GetAsync($"api/ScheduledEvent?from={today:yyyy-MM-dd}");
            if (eventsResponse.IsSuccessStatusCode)
            {
                var upcoming = await eventsResponse.Content.ReadFromJsonAsync<List<ScheduledEventDto>>();
                model.NextEvents = upcoming!.Take(3).ToList();
            }

            // The playbooks this user can open
            var playbooksResponse = await _client.GetAsync("api/Playbook");
            if (playbooksResponse.IsSuccessStatusCode)
            {
                model.Playbooks = (await playbooksResponse.Content.ReadFromJsonAsync<List<PlaybookDto>>())!;
            }

            // Coaches see the playbook changes that are waiting for the head coach
            if (model.Me.Role != UserRole.Player)
            {
                var waitingResponse = await _client.GetAsync($"api/ApprovalRequest?status={ApprovalStatus.Pending}");
                if (waitingResponse.IsSuccessStatusCode)
                {
                    model.WaitingChanges = (await waitingResponse.Content.ReadFromJsonAsync<List<ApprovalRequestDto>>())!;
                }
            }

            // A coach is told here about their own changes that the head coach rejected, until they have opened them.
            // The head coach publishes directly, so there is never one of these to tell them about.
            if (model.Me.Role == UserRole.Coordinator || model.Me.Role == UserRole.PositionCoach)
            {
                var rejectedResponse = await _client.GetAsync($"api/ApprovalRequest?status={ApprovalStatus.Rejected}");
                if (rejectedResponse.IsSuccessStatusCode)
                {
                    var rejected = (await rejectedResponse.Content.ReadFromJsonAsync<List<ApprovalRequestDto>>())!;
                    model.SentBackChanges = rejected.Where(r => r.IsNewDecision).ToList();
                }
            }

            // Film: what was shared with a player, or the team's cutups for a coach
            var cutupsResponse = await _client.GetAsync("api/Cutup");
            if (cutupsResponse.IsSuccessStatusCode)
            {
                model.Cutups = (await cutupsResponse.Content.ReadFromJsonAsync<List<CutupDto>>())!;
            }

            // A player sees what has been counted for them this week
            if (model.Me.Role == UserRole.Player)
            {
                var activityResponse = await _client.GetAsync("api/Activity/me?weeks=1");
                if (activityResponse.IsSuccessStatusCode)
                {
                    var activity = await activityResponse.Content.ReadFromJsonAsync<PlayerActivityDto>();
                    model.MyWeek = activity!.Weeks.FirstOrDefault();
                }
            }

            return View(model);   // Dashboard View
        }

        // GET: Home/Guide
        // GET: Home/Guide?role=players
        // How to use the site, role by role. Anyone may read it, signed in or not.
        [AllowAnonymous]
        public IActionResult Guide(string? role)
        {
            string[] guides = { "head-coach", "coaches", "players" };

            // The guide written for the reader's own role; nobody's when not signed in
            string own = User.IsHeadCoach() ? guides[0] : User.IsCoach() ? guides[1] : User.IsPlayer() ? guides[2] : string.Empty;

            // The open guide is the one the address asks for, else the reader's own, else the first
            ViewData["OwnGuide"] = own;
            ViewData["OpenGuide"] = guides.Contains(role) ? role : own != string.Empty ? own : guides[0];

            return View();   // Guide View
        }

        // GET: Home/Privacy
        [AllowAnonymous]
        public IActionResult Privacy()
        {
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
