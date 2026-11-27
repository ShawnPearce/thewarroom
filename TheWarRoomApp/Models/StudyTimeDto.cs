namespace TheWarRoomApp.Models
{
    // The three numbers of the activity report. They are measured separately and never added together:
    // being signed in is not the same as studying. They show activity, not proof of learning.
    public class StudyTimeDto
    {
        // Time signed in: from each sign-in to its last request
        public int LoginSeconds { get; set; }

        // Time a shared film was actually playing
        public int FilmSeconds { get; set; }

        // Time actively spent on playbook pages
        public int PlaybookSeconds { get; set; }

        public int SignIns { get; set; }
    }
}
