using Notatki.Command;
using Notatki.Model;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Notatki.ViewModel
{
    public class MainWindowViewModel : ViewModelBase
    {
        private string _newNoteTitle = string.Empty;
        private string _newNoteContent = string.Empty;

        public ObservableCollection<Note> Notes { get; } = [];

        public string NewNoteTitle
        {
            get
            {
                return _newNoteTitle;
            }
            set
            {
                if (_newNoteTitle != value)
                {

                    _newNoteTitle = value;
                    OnPropertyChanged();
                }
            }
        }

        public string NewNoteContent
        {
            get
            {
                return _newNoteContent;
            }
            set
            {

                _newNoteContent = value;
                OnPropertyChanged();

            }
        }

        public ICommand AddNoteCommand { get; }
        public ICommand DeleteNoteCommand { get; }

        public MainWindowViewModel()
        {
            AddNoteCommand = new RelayCommand(AddNote, CanAddNote);
            DeleteNoteCommand = new RelayCommand(DeleteNote);
        }


        private bool CanAddNote(object? obj)
        {
            return !string.IsNullOrWhiteSpace(NewNoteTitle) && !string.IsNullOrWhiteSpace(NewNoteContent);
        }

        private void AddNote(object parameter)
        {
            Notes.Add(new Note()
            {
                Title = NewNoteTitle,
                Content = NewNoteContent
            });

            NewNoteTitle = string.Empty;
            NewNoteContent = string.Empty;
        }

        private void DeleteNote(object obj)
        {
           if(obj is Note note)
            {
                Notes.Remove(note);
            }
        }
    }
}
