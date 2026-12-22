using System;

namespace QuizPortal
{
    public class Submission
    {
        public int UserId;
        public string Username;
        public int[] Chosen;
        public string[] Correct;
        public int Priority;
        public int BurstMs;
        public int RemainingMs;
        public DateTime Arrived, Started, Finished;
    }
}