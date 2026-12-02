using Notatki.Command;
using Notatki.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO.Packaging;
using System.Text;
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

        public ICommand AddNoteCommand { get;  }

        public MainWindowViewModel()
        {
            AddNoteCommand = new RelayCommand(AddNote, CanAddNote);
        }

        private bool CanAddNote(object? _)
        {
            return !string.IsNullOrWhiteSpace(NewNoteTitle) && !string.IsNullOrWhiteSpace(NewNoteContent);
        }

        private void AddNote(object? obj)
        {
            Notes.Add(new Note()
            {
                Title = NewNoteTitle,
                Content = NewNoteContent
            });

            NewNoteTitle = string.Empty;
            NewNoteContent = string.Empty;
        }
    }
}
