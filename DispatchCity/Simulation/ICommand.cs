namespace DispatchCity.Simulation;

public interface ICommand
{
    bool CanExecute();
    void Execute();
}