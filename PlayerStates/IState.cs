public interface IState
{
    public void Enter();
    public void Exit();
    public void Pause();
    public void Resume();
    public void Update(double delta);
}