using LinkSelection.MyCommands;
using LinkSelection.RevitCommands.Commands;
using System.ComponentModel;

public class FindWithIDViewModel : INotifyPropertyChanged
{
    public MyCommand DoneCommand { get; set; }

    public FindWithIDViewModel()
    {
        DoneCommand = new MyCommand(DoneCommandExcute, CanExecuteDoneCommand);
        ID = "";
    }

    private bool _isInputValid;
    public bool IsInputValid
    {
        get => _isInputValid;
        set
        {
            if (_isInputValid != value)
            {
                _isInputValid = value;
                OnPropertyChanged(nameof(IsInputValid));
                DoneCommand.RaiseCanExecuteChanged(); // Notify command to re-evaluate
            }
        }
    }

    private string _Id;
    public string ID
    {
        get => _Id;
        set
        {
            if (_Id != value)
            {
                _Id = value;
                OnPropertyChanged(nameof(ID));
                // Update validation immediately when ID changes
                IsInputValid = !string.IsNullOrWhiteSpace(_Id) && _Id.Length >= 5 &&
                   int.TryParse(_Id, out _); ;
            }
        }
    }

    public void DoneCommandExcute()
    {
        FindWithID.CollectLinkedElements(ID);
    }

    private bool CanExecuteDoneCommand()
    {
        return IsInputValid;
    }

    public event PropertyChangedEventHandler PropertyChanged;
    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}