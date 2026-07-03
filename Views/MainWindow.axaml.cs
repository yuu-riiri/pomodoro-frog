using Avalonia.Controls;
using System.Collections.ObjectModel;
using System;
using System.Threading.Tasks;
using System.Linq;

namespace AppChistes;
/*
 * Ventana principal de la aplicación.
 * 
 * Contiene la lógica para manejar los temporizadores de trabajo y descanso, así como la gestión de tareas.
 * 
 * _workTimer: Temporizador para el tiempo de trabajo.
 * _breakTimer: Temporizador para el tiempo de descanso.
 * Tasks: Colección observable de tareas.
 * TitleVM: ViewModel para el título de la aplicación.
 * FrogVM: ViewModel para el personaje de la rana.
 * _wasOnBreak: Indica si el usuario estaba en un descanso antes de pausar.
 * _skipDeleteWarning: Indica si se debe omitir la advertencia al eliminar tareas completadas.
 */
public partial class MainWindow : Window
{
    private StudyTimer? _workTimer;
    private StudyTimer? _breakTimer;
    public ObservableCollection<TaskItem> Tasks { get; } = new();
    public TitleViewModel TitleVM { get; } = new();
    public FrogViewModel FrogVM { get; } = new();
    private bool _wasOnBreak = false; 
    private bool _skipDeleteWarning = false; 
    public MainWindow()
    {
        InitializeComponent();   
        DataContext = this;

        Tasks.CollectionChanged += (s, e) =>
        {
            if (e.NewItems != null)
            foreach(TaskItem t in e.NewItems)
            t.PropertyChanged += (_, _) => CheckAllTasksDone(); 
        };

        foreach (var t in Tasks) t.PropertyChanged += (_, _) => CheckAllTasksDone(); 

        _workTimer = new StudyTimer(PomodoroModes.All[0].WorkMinutes); // Inicializa con el primer modo
        _workTimer.OnTick += (time) => WorkDisplay.Text = time; 
       
        _workTimer.OnFinished += () =>
        {
          _breakTimer?.Start();
          FrogVM.CurrentPhase = Phase.Break;   
          _wasOnBreak = true; 
          FrogVM.SayOne("¡Es hora de descansar!") ; 
          SoundHelper.Play("alarm.wav");
        };

        _breakTimer = new StudyTimer(PomodoroModes.All[0].BreakMinutes); // Inicializa con el primer modo
        _breakTimer.OnTick += (time) => BreakDisplay.Text = time;
        
        _breakTimer.OnFinished += () =>
        {
          _workTimer?.Start(); 
          FrogVM.CurrentPhase = Phase.Working;   
          _wasOnBreak = false; 
          FrogVM.SayOne("¡Devuelta a trabajar!"); 
          SoundHelper.Play("alarm.wav"); 
        };
        
        CreateModeButtons();  
        _workTimer.SetMinutes(PomodoroModes.All[0].WorkMinutes); // Establece el tiempo inicial del temporizador
        _breakTimer.SetMinutes(PomodoroModes.All[0].BreakMinutes); // Establece el tiempo inicial del temporizador de descanso

        FrogVM.Say(FrogPhrases.Welcome, silent: true);

        StartBannerAnimation(); 

        StartFrogAnimation(); 
    }

    private void SetMode(PomodoroMode mode)
    {
        SoundHelper.Play("click.wav");
        _workTimer?.SetMinutes(mode.WorkMinutes);
        _breakTimer?.SetMinutes(mode.BreakMinutes);
        FrogVM.SayOne(mode.FrogComment, silent: true); 
    }
    
    // Método para iniciar el temporizador
    private void StartButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        SoundHelper.Play("click.wav"); 
        if (FrogVM.CurrentPhase == Phase.Paused)
        {
            if (_wasOnBreak)
            {
                _breakTimer?.Start(); 
                FrogVM.CurrentPhase = Phase.Break; 
            }
            else
            {
                _workTimer?.Start(); 
                FrogVM.CurrentPhase = Phase.Working; 
            }
        } 
        else if (_wasOnBreak)
        {
            _breakTimer?.Start(); 
            FrogVM.CurrentPhase = Phase.Break; 
        }
        else
        {
            _workTimer?.Start(); 
            FrogVM.CurrentPhase = Phase.Working; 
            _wasOnBreak = false; 
        } 
    }

    private void PauseButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        SoundHelper.Play("click.wav"); 
        if (FrogVM.CurrentPhase == Phase.Paused)
        return; 

        if (FrogVM.CurrentPhase == Phase.Break)
        {
            _wasOnBreak = true; 
            _breakTimer?.Pause(); 
            FrogVM.Say(FrogPhrases.BreakPaused); 
        }
        else
        {
            _wasOnBreak = false; 
            _workTimer?.Pause(); 
            FrogVM.Say(FrogPhrases.Paused);
        }
        FrogVM.CurrentPhase = Phase.Paused;
    }

    private void ResetButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        SoundHelper.Play("click.wav");         
        if (FrogVM.CurrentPhase == Phase.Break ||
           (FrogVM.CurrentPhase == Phase.Paused && _wasOnBreak))
        {
            _breakTimer?.Reset(); 
            _wasOnBreak = true; 
            FrogVM.Say(FrogPhrases.BreakReset);
        }
        else
        {
            _workTimer?.Reset(); 
            _wasOnBreak = false; 
        }
        FrogVM.CurrentPhase = Phase.Stopped;
    }

    private void CreateModeButtons()
    {
        foreach (var modo in PomodoroModes.All)
        {
            var image = new Image
            {
                Source = new Avalonia.Media.Imaging.Bitmap(
                    Avalonia.Platform.AssetLoader.Open(
                        new System.Uri($"avares://AppChistes/Assets/{modo.ImageFile}"))),
                    Width = 110,
                    Height = 36  
            };

            var button = new Button
            {
                Content = image, 
                Background = Avalonia.Media.Brushes.Transparent,
                BorderThickness = new Avalonia.Thickness(0),
                Padding = new Avalonia.Thickness(0),
                Margin = new Avalonia.Thickness(4, 0)
            };

            button.Click += (s, e) => SetMode(modo);
            ModeButtons.Children.Add(button);
        }
    }

    private void AddTask_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        string texto = NewTaskInput.Text?.Trim() ?? "";

        if (!string.IsNullOrEmpty(texto))
        {
            Tasks.Add(new TaskItem { Text = texto });
            NewTaskInput.Text = "";
            SoundHelper.Play("task_add.wav"); 
        }
    }

    private async void DeleteTask_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is Button button && button.DataContext is TaskItem task)
        {
            if (task.IsDone && !_skipDeleteWarning)
            {
                var confirm = new ConfirmDeleteWindow(); 
                await confirm.ShowDialog(this); 

                if (confirm.SkipFromNow)
                _skipDeleteWarning = true; 

                if (!confirm.Confirmed)
                return; 
            }

            Tasks.Remove(task); 
            SoundHelper.Play("trash.wav"); 
        }
    }

    private void StartBannerAnimation()
    {
        double position = 0; 
        var bannerTimer= new Avalonia.Threading.DispatcherTimer
        {
            Interval = System.TimeSpan.FromMilliseconds(30)
        };
        bannerTimer.Tick += (s, e) =>
        {
            position -= 0.5; // velocidad (más negativo = más rápido)
            if (position <= -820) // cuando se desplaza completamente, reinicia
            {
                position = 0; 
            }
            Avalonia.Controls.Canvas.SetLeft(BannerImage1, position); 
            Avalonia.Controls.Canvas.SetLeft(BannerImage2, position + 820); 
        };
        bannerTimer.Start(); 
    }

    private void StartFrogAnimation()
    {
        int tick = 0; 
        var frogTimer = new Avalonia.Threading.DispatcherTimer
        {
            Interval = System.TimeSpan.FromMilliseconds(150)
        };
        frogTimer.Tick += (s, e) =>
        {
            tick ++; 
            string frame; 

            if (FrogVM.IsSpeaking)
            {
                if (tick % 4 < 2)
                    frame = "frog_6.png";
                else 
                    frame = "frog_7.png"; 
            }
            else
            {

            int cycle = tick % 54; 

            if (cycle == 47)
                frame = "frog_3.png"; 
            else if (cycle == 48)
                frame = "frog_4.png"; 
            else if (cycle == 49)
                frame = "frog_5.png"; 
            else if (cycle == 50)
                frame = "frog_4.png"; 
            else if (cycle == 51)
                frame = "frog_3.png"; 
            
            else if (tick % 4 < 2)
                frame = "frog_1.png"; 
            else 
                frame = "frog_2.png";    
            }    

            FrogImage.Source = new Avalonia.Media.Imaging.Bitmap(
                Avalonia.Platform.AssetLoader.Open(
                    new System.Uri($"avares://AppChistes/Assets/{frame}")
            ));                      
        };
        frogTimer.Start(); 
    }

    private void CheckAllTasksDone()
    {
        if (Tasks.Count > 0 && Tasks.All(t => t.IsDone))
        {
            FrogVM.SayOne("¡Completaste todo! Felicidades.", silent: true);
            SoundHelper.Play("alarm.wav"); 
        }
    }
}