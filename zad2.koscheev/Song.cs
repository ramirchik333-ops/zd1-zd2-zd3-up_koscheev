using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad2.koscheev
{
    class Song
    {
        public string author;
        public string title;
        public Song(string aut, string t)
        {
            author = aut;
            title = t;
        }
        public override string ToString()
        {
            return $"{author} - {title}";
        }
    }
}
