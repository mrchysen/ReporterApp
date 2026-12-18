using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using ReporterApp.Core.Cars;
using ReporterApp.Core.Reports;
using ReporterApp.WindowApp.Pages.NewDesign.ReportPage.Commands;
using ReporterApp.WindowApp.Utils;
using System.Windows.Input;

namespace ReporterApp.WindowApp.Pages.NewDesign.ReportPage;

public partial class ReportPageViewModel :
    ObservableObject,
    IRecipient<CarsChangedMessage>,
    IRecipient<ReportBuilderChangedMessage>,
    IRecipient<ReportDateChangedMessage>,
    IRecipient<ActiveGroupChangedMessage>
{
    private readonly IMessenger _messenger;
    private List<Car> _cars;
    private IReportBuilder? _reportBuilder;
    private CarEnumerator _carEnumerator;
    private DateTime _date;
    private string _groupName;

    private NextCarCommand _nextCarCommand;
    private PrevCarCommand _prevCarCommand;
    private WorkStatusChangeCommand _workStatusChangeCommand;
    private ChangeFuelCommand _changeFuelCommand;
    private PhotoAddedCommand _photoAddedCommand;
    private Change24ETStatusCommand _change24ETStatusCommand;
    private ChangeParkingCommand _changeParkingCommand;
    private ChangeAddedInfoCommand _changeAddedInfoCommand;

    public ReportPageViewModel(
        IReportSessionState sessionState,
        IMessenger messenger)
    {
        _messenger = messenger;
        _cars = sessionState.Cars ?? [];
        _reportBuilder = sessionState.ReportBuilder;
        _date = sessionState.ReportDate;
        _groupName = sessionState.ActiveGroup?.Name ?? string.Empty;

        _carEnumerator = new(_cars);
        _messenger.RegisterAll(this);

        _nextCarCommand = new(_carEnumerator);
        _prevCarCommand = new(_carEnumerator);
        _changeFuelCommand = new(_carEnumerator);
        _photoAddedCommand = new(_carEnumerator);
        _changeParkingCommand = new(_carEnumerator);
        _changeAddedInfoCommand = new(_carEnumerator);
        _change24ETStatusCommand = new(_carEnumerator);
        _workStatusChangeCommand = new(_carEnumerator);

        _carEnumerator.PropertyChanged += (o, e) =>
        {
            if (e.PropertyName == "Current")
            {
                OnPropertyChanged(nameof(CurrentCarNumber));
                OnPropertyChanged(nameof(IsCurrentCarWorked));
                OnPropertyChanged(nameof(IsPhotoAdded));
                OnPropertyChanged(nameof(Was24ETArrive));
                OnPropertyChanged(nameof(WasParking));
                OnPropertyChanged(nameof(AddedInfoStatus));
                OnPropertyChanged(nameof(IsFueled));

                CreateReportText();
            }
        };
    }

    public string CurrentCarNumber => _carEnumerator.Current.Number;
    public bool IsCurrentCarWorked => _carEnumerator.Current.IsWorked;
    public bool IsPhotoAdded => _carEnumerator.Current.WasScreen;
    public bool Was24ETArrive => _carEnumerator.Current.Was24kmET;
    public bool WasParking => _carEnumerator.Current.Parking.Count > 0;
    public bool AddedInfoStatus => _carEnumerator.Current.AddInformation.Count > 0;
    public bool IsFueled => CarUtils.IsCarWasFueled(_carEnumerator.Current);

    public IReportBuilder? Builder
    {
        get => _reportBuilder;
        set
        {
            if (SetProperty(ref _reportBuilder, value))
            {
                CreateReportText();
            }
        }
    }

    public List<Car> Cars
    {
        get => _cars;
        set
        {
            SetProperty(ref _cars, value);
            _carEnumerator.Cars = _cars;
            CreateReportText();
        }
    }

    public string ReportText => _reportBuilder?.Build(_cars, _date, _groupName) ?? string.Empty;

    public ICommand NextCarCommand => _nextCarCommand;
    public ICommand PrevCarCommand => _prevCarCommand;
    public ICommand WorkStatusChangeCommand => _workStatusChangeCommand;
    public ICommand ChangeFuelCommand => _changeFuelCommand;
    public ICommand PhotoAddedCommand => _photoAddedCommand;
    public ICommand Change24ETStatusCommand => _change24ETStatusCommand;
    public ICommand ChangeParkingCommand => _changeParkingCommand;
    public ICommand ChangeAddedInfoCommand => _changeAddedInfoCommand;

    public void ResetCarInEnumerator() => _carEnumerator.Reset();

    public void Receive(CarsChangedMessage message)
    {
        Cars = message.Cars;

        if (message.WithReset)
        {
            ResetCarInEnumerator();
        }
    }

    public void Receive(ReportBuilderChangedMessage message)
        => Builder = message.Builder;

    public void Receive(ReportDateChangedMessage message)
    {
        _date = message.Date;
        CreateReportText();
    }

    public void Receive(ActiveGroupChangedMessage message)
    {
        _groupName = message.Group?.Name ?? string.Empty;
        CreateReportText();
    }

    private void CreateReportText() => OnPropertyChanged(nameof(ReportText));
}
