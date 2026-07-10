namespace Code.GamePlay.FinitStateMachine
{
    public class TimerUtils
    {
        public static bool EvaluateTimer(ref float timer, float interval, float deltaTime)
        {
            timer += deltaTime;
            if (timer >= interval)
            {
                timer = 0f;
                return true;
            }
            return false;
        }
    }
}