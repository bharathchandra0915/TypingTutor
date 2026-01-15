using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using TypingTutor.Helpers;
using TypingTutor.Models;
using System.Collections.ObjectModel;
using System.Windows.Media;
using System.Windows.Threading;

namespace TypingTutor.ViewModels
{
    public class TypingTestViewModel : BaseViewModel
    {
        private string _displayText;
        private int _currentIndex = 0;
        private bool _hasStartedTyping = false;
        private DispatcherTimer _timer;
        private DateTime _startTime;
        private int _totalKeystrokes = 0;
        private int _correctKeystrokes = 0;
        public ObservableCollection<TypingCharModel> Characters { get; } = new ObservableCollection<TypingCharModel>();


        public ICommand KeyPressedCommand { get; }

        public string DisplayText
        {
            get => _displayText;
            set
            {
                _displayText = value;
                OnPropertyChanged();
            }
        }

        private int _elapsedSeconds;
        public int ElapsedSeconds
        {
            get => _elapsedSeconds;
            set
            {
                _elapsedSeconds = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(WPM));
                OnPropertyChanged(nameof(Accuracy));
            }
        }

        public int WPM
        {
            get
            {
                if (ElapsedSeconds == 0) return 0;

                double minutes = ElapsedSeconds / 60.0;
                return (int)((_correctKeystrokes / 5.0) / minutes);
            }
        }

        public int Accuracy
        {
            get
            {
                if (_totalKeystrokes == 0) return 100;
                return (int)((_correctKeystrokes / (double)_totalKeystrokes) * 100);
            }
        }

        private void StartTimer()
        {
            _startTime = DateTime.Now;

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };

            _timer.Tick += (s, e) =>
            {
                ElapsedSeconds = (int)(DateTime.Now - _startTime).TotalSeconds;
            };

            _timer.Start();
        }

        private void StopTimer()
        {
            _timer?.Stop();
        }

        public TypingTestViewModel()
        {
            LoadRandomParagraph();
            KeyPressedCommand = new RelayCommand(OnKeyPressed);
        }

        private void LoadRandomParagraph()
        {
            var paragraphs = new List<ParagraphModel>
            {
            new ParagraphModel { Text = "c is a strongly typed language that helps catch errors at compile time" },
            new ParagraphModel { Text = "wpf uses xaml to define ui layouts separately from application logic" },
            new ParagraphModel { Text = "mvvm stands for model view viewmodel and promotes separation of concerns" },
            new ParagraphModel { Text = "inotifypropertychanged enables automatic ui updates in wpf bindings" },
            new ParagraphModel { Text = "databinding in wpf can be oneway twoway or onetime based on needs" },
            new ParagraphModel { Text = "commands in wpf replace button click events in mvvm architecture" },
            new ParagraphModel { Text = "observablecollection notifies the ui when items are added or removed" },
            new ParagraphModel { Text = "dependency properties are the backbone of wpf powerful styling system" },
            new ParagraphModel { Text = "the dispatcher ensures ui updates run on the main ui thread in wpf" },
            new ParagraphModel { Text = "mvvm makes wpf applications easier to test and maintain" }

            };


            DisplayText = paragraphs[0].Text;
            string text = DisplayText;

            Characters.Clear();
            
            foreach(char c in text)
            {
                Characters.Add(new TypingCharModel
                {
                    Character = c,
                    Foreground = Brushes.Gray,
                });
            }
        }

        private void OnKeyPressed(object parameter)
        {
            if (parameter is not Key key)
                return;

            if (!_hasStartedTyping)
            {
                _hasStartedTyping = true;
                StartTimer();
            }

            char typedChar = KeyToChar(key);
            if (typedChar == '\0') return;

            _totalKeystrokes++;

            if (_currentIndex >= Characters.Count)
                return;

            char expectedChar = Characters[_currentIndex].Character;

            if (typedChar == expectedChar)
            {
                Characters[_currentIndex].Foreground = Brushes.White;
                _currentIndex++;
                _correctKeystrokes++;

                if(_currentIndex == Characters.Count)
                {
                    StopTimer();
                }
            }
            else
            {
                Characters[_currentIndex].Foreground = Brushes.Red;
            }
        }



        private char KeyToChar(Key key)
        {
            if(key >= Key.A && key<=Key.Z) return key.ToString().ToLower()[0];

            if(key == Key.Space) return ' ';

            return '\0';
        }
    }
}
