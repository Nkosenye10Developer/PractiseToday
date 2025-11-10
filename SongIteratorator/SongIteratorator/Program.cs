using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SongIteratorator
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }
        public class Song
        {
            public string Name { get; set; }
            public string Artist { get; set; }
            public Song (string name, string artist)
            {
                Name = name;
                Artist = artist;
            }
        }

        public interface ISongIterator
        {
            Song First();
            Song Next();
            Song CurrentSong();
            bool IsDone();
        }

        public interface IPlaylistCollection
        {
            ISongIterator CreateIterator();
        }

        public class SongIterator : ISongIterator
        {
            private SongCollection _collection;
            private int _current = 0;

            public SongIterator(SongCollection collection)
            {
                _collection = collection;
            }

            public Song First()
            {
                _current = 0;
                return CurrentSong();
            }

            public Song Next()
            {
                _current++;
                return CurrentSong();
            }
            public Song CurrentSong()
            {
                if (_current < _collection.Count)
                    return _collection[_current];
                return null;
            }

            public bool IsDone()
            {
                return _current >= _collection.Count;
            }
        }



        public class SongCollection
        {
            private List<Song> _songs = new List<Song>();

            public void AddSong(Song song)
            {
                _songs.Add(song);
            }

            public ISongIterator CreateIterator()
            {
                return new SongIterator(this);
            }

            public int Count => _songs.Count;
            public Song this[int index] => _songs[index];
        }



    }
}
