using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace TypingTutor.Models
{
    public class TypingCharModel : INotifyPropertyChanged
    {
        private Brush _foreground;

        public char Character { get; set; }

        public Brush Foreground
        {
            get => _foreground;
            set
            {
                _foreground = value;
                OnPropertyChanged();
            }
        }

        private double _cursorOpacity;
        public double CursorOpacity
        {
            get => _cursorOpacity;
            set
            {
                _cursorOpacity = value;
                OnPropertyChanged();
            }
        }

        private bool _isCursorHere;
        public bool IsCursorHere
        {
            get => _isCursorHere;
            set
            {
                _isCursorHere = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
