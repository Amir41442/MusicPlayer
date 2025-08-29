using MusicPlayerV1.Core;
using MusicPlayerV1.MVVM.Model;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace MusicPlayerV1.MVVM.ViewModel
{
    public class MainWindowViewModel : CommandsAndInit
    {
        public MainWindowViewModel()
        {
            AllSongs.Add(new Song { Duration = "2:00", Name = "Femtanyl", Path = "C:\\Users\\fifid\\Downloads\\femtanyl - CHASER.mp3" });
        }
    }

    public class MediaPlayerHandler : OnPropertyChangedBase
    {
        private Song _currentSong;
        public Song CurrentSong
        {
            get { return _currentSong; }
            set
            {
                _currentSong = value;
                MusicPlayer.Source = new Uri(CurrentSong.Path);

                OnPropertyChanged();
            }
        }
        public ObservableCollection<Song> AllSongs { get; set; } = [];

        public MediaElement MusicPlayer;
        public bool MusicPlayerState;

        public TimeSpan TotalDuration
        {
            get
            {
                if (MusicPlayer != null && MusicPlayer.NaturalDuration.HasTimeSpan)
                    return MusicPlayer.NaturalDuration.TimeSpan;

                return TimeSpan.Zero;
            }
        }
        public TimeSpan CurrentTime
        {
            get
            {
                return MusicPlayer?.Position ?? TimeSpan.Zero;
            }
            set
            {
                if (!MusicPlayerExists())
                    return;

                MusicPlayer.Position = value;
            }
        }
        public double CurrentTimePercent
        {
            get
            {
                if (!MusicPlayerExists())
                    return 0;

                double percent = (CurrentTime.TotalSeconds * 100) / TotalDuration.TotalSeconds;

                return percent;
            }
            set
            {
                if (!MusicPlayerExists())
                    return;

                TimeSpan currentPoint = TimeSpan.FromSeconds((value * TotalDuration.TotalSeconds) / 100);

                MusicPlayer.Position = currentPoint;
            }
        }

        public bool MusicPlayerExists()
        {
            if (CurrentSong == null || MusicPlayer == null)
                return false;

            return true;
        }
    }

    public class CommandsAndInit : MediaPlayerHandler
    {
        private DispatcherTimer _dispatcherTimer = new();

        #region commands
        public ICommand MusicPlayerLoadedCommand { get; set; }
        public ICommand SetCurrentSongCommand { get; set; }
        public ICommand PausePlayCommand { get; set; }
        public ICommand TenSecondsForwardCommand { get; set; }
        public ICommand TenSecondsBackCommand { get; set; }
        public ICommand NextSongCommand { get; set; }
        public ICommand PreviousSongCommand { get; set; }
        #endregion

        protected CommandsAndInit()
        {
            _dispatcherTimer.Tick += DispatcherTimer_Tick;
            _dispatcherTimer.Interval = TimeSpan.FromMilliseconds(100);

            #region commandsInit
            MusicPlayerLoadedCommand = new RelayCommand(MusicPlayerLoaded);
            SetCurrentSongCommand = new RelayCommand(SetCurrentSong);
            PausePlayCommand = new RelayCommand(PausePlay);
            TenSecondsForwardCommand = new RelayCommand(TenSecondsForward);
            TenSecondsBackCommand = new RelayCommand(TenSecondsBack);
            NextSongCommand = new RelayCommand(NextSong);
            PreviousSongCommand = new RelayCommand(PreviousSong);
            #endregion
        }

        #region functionsForCommands
        private void MusicPlayerLoaded(object sender)
        {
            if (sender is MediaElement media)
            {
                MusicPlayer = media;
            }

            MusicPlayer.Play();
            MusicPlayerState = true;

            MusicPlayer.MediaEnded += OnMusicPlayerEnded;
            MusicPlayer.MediaOpened += OnMusicPlayerOpened;
        }
        private void OnMusicPlayerEnded(object sender, EventArgs e)
        {
            MusicPlayer.Stop();
            MusicPlayerState = false;

            _dispatcherTimer.Stop();
        }
        private void OnMusicPlayerOpened(object sender, EventArgs e)
        {
            _dispatcherTimer.Start();

            OnPropertyChanged(nameof(TotalDuration));
        }
        private void DispatcherTimer_Tick(object sender, EventArgs e)
        {
            OnPropertyChanged(nameof(CurrentTime));
            OnPropertyChanged(nameof(CurrentTimePercent));
        }
        private void SetCurrentSong(object sender)
        {
            if (sender is Song song && MusicPlayer != null)
            {
                CurrentSong = song;
            }
        }
        private void PausePlay(object sender)
        {
            if (!MusicPlayerExists())
                return;

            if (MusicPlayerState == true)
            {
                MusicPlayer.Pause();
                MusicPlayerState = false;
            }
            else
            {
                MusicPlayer.Play();
                MusicPlayerState = true;
            }
        }
        private void TenSecondsForward(object sender)
        {
            if (!MusicPlayerExists())
                return;

            MusicPlayer.Position = (MusicPlayer.Position + TimeSpan.FromSeconds(10));
        }
        private void TenSecondsBack(object sender)
        {
            if (!MusicPlayerExists())
                return;

            MusicPlayer.Position = (MusicPlayer.Position - TimeSpan.FromSeconds(10));
        }
        private void NextSong(object sender)
        {
            if (!MusicPlayerExists())
                return;

            int currentIndex = AllSongs.IndexOf(CurrentSong);

            if (currentIndex == AllSongs.Count - 1)
            {
                CurrentSong = AllSongs[0];
                return;
            }

            CurrentSong = AllSongs[currentIndex + 1];
        }
        private void PreviousSong(object sender)
        {
            if (!MusicPlayerExists())
                return;

            int currentIndex = AllSongs.IndexOf(CurrentSong);

            if (currentIndex == 0)
            {
                CurrentSong = AllSongs[AllSongs.Count - 1];
                return;
            }

            CurrentSong = AllSongs[currentIndex - 1];
        }
        #endregion
    }
}
