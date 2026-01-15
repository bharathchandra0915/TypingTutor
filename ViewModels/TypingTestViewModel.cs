using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TypingTutor.Models;

namespace TypingTutor.ViewModels
{
    public class TypingTestViewModel : BaseViewModel
    {
        private string _displayText;

        public string DisplayText
        {
            get => _displayText;
            set
            {
                _displayText = value;
                OnPropertyChanged();
            }
        }

        public TypingTestViewModel()
        {
            LoadRandomParagraph();
        }

        private void LoadRandomParagraph()
        {
            var paragraphs = new List<ParagraphModel>
{
    new ParagraphModel { Text = "C# is a strongly typed language that helps catch errors at compile time." },
    new ParagraphModel { Text = "WPF uses XAML to define UI layouts separately from application logic." },
    new ParagraphModel { Text = "MVVM stands for Model View ViewModel and promotes separation of concerns." },
    new ParagraphModel { Text = "INotifyPropertyChanged enables automatic UI updates in WPF bindings." },
    new ParagraphModel { Text = "DataBinding in WPF can be OneWay, TwoWay, or OneTime based on needs." },
    new ParagraphModel { Text = "Commands in WPF replace button click events in MVVM architecture." },
    new ParagraphModel { Text = "ObservableCollection notifies the UI when items are added or removed." },
    new ParagraphModel { Text = "Dependency properties are the backbone of WPF’s powerful styling system." },
    new ParagraphModel { Text = "The Dispatcher ensures UI updates run on the main UI thread in WPF." },
    new ParagraphModel { Text = "MVVM makes WPF applications easier to test and maintain." }
};


            DisplayText = paragraphs[0].Text;
        }
    }
}
