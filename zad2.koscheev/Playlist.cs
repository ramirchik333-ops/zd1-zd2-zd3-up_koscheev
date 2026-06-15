using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad2.koscheev
{
    class Playlist
    {
        private List<Song> s;
        private int cur;
        public Playlist()
        {
            s = new List<Song>();
            cur = 0;
        }
        //добавить музыку
        public void AddS(string aut, string tt)
        {
            s.Add(new Song(aut, tt));
        }
        //текущая песня
        public Song C()
        {
            if (s.Count == 0)
                throw new Exception("плейлист пуст");
            return s[cur];
        }
        //следующая песня
        public Song Next()
        {
            if (s.Count == 0)
                throw new Exception("плейлист пуст");
            if (cur + 1 < s.Count)
                cur++;
            else cur = 0;
            return s[cur];
        }
        //предыдущая песня
        public Song PS()
        {
            if (s.Count == 0)
                throw new Exception("плейлист пуст");
            if (cur - 1 >= 0)
                cur--;
            else
                cur = s.Count - 1;
            return s[cur];
        }
        //с начала
        public Song GTS()
        {
            if (s.Count == 0)
                throw new Exception("плейлист пуст");
            cur = 0;
            return s[cur];
        }
        //начинается с определенной песни
        public Song GTI(int index)
        {
            if (index < 0 || index >= s.Count)
                throw new Exception("неверный индекс");
            cur = index;
            return s[cur];
        }
        //удаляем по индексу
        public bool RA(int index)
        {
            if (index < 0 || index >= s.Count)
                return false;
            s.RemoveAt(index);
            if (s.Count == 0)
                cur = 0;
            else if (cur >= s.Count)
                cur = s.Count - 1;
            return true;
        }
        //очистка
        public void Clear()
        {
            s.Clear();
            cur = 0;
        }
        //получение информации о текущей песне
        public string GCI()
        {
            if (s.Count == 0)
                return "нет песен";
            return $"сейчас играет {s[cur]}";
        }
        //весь плейлист
        public string GAS()
        {
            if (s.Count == 0)
                return "плейлист пуст";
            StringBuilder sd = new StringBuilder();
            sd.AppendLine("--- мой плейлсит ---\n");
            for (int i = 0; i < s.Count; i++)
            {
                string ma = (i == cur) ? "play" : " ";
                sd.AppendLine($"{ma}{i + 1}. {s[i]}");
            }
            return sd.ToString();
        }
    }
}
