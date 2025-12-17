using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace student
{
    internal class WordDictionary
    {
        private Dictionary<string, List<string>> _dictionary = new Dictionary<string, List<string>>();
        public string Name { get; set; }

        public bool AddWord(string word, List<string> translater)
        {
            if (_dictionary.Any(x => x.Key.Equals(word, StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }
            if (!translater.All(t => !string.IsNullOrWhiteSpace(t)))
            {
                return false;
            }
            _dictionary[word.ToLower()] = translater.Select(t => t.ToLower()).ToList();
            Console.WriteLine("added");
            return true;
        }

        public List<string> FindTranslation(string word)
        {
            var wordkey = _dictionary.Keys.FirstOrDefault(k => k.Equals(word, StringComparison.OrdinalIgnoreCase));
            if (wordkey != null)
            {
                return _dictionary[wordkey];
            }
            return new List<string>();

                
        }
        public bool RemoveWord(string word)
        {
            var wordKey = _dictionary.Keys.FirstOrDefault
                (
                k => k.Equals(word, StringComparison.OrdinalIgnoreCase)
                );
            if (wordKey != null)
            {
                _dictionary.Remove(wordKey);
                return true;
            }

            return false;
        }

    }

    public bool  RemoveTranslation(string word, string translation)
        {
            var wordKey = _dictionary.Keys.FirstOrDefault
                (
                k => k.Equals(word, StringComparison.OrdinalIgnoreCase)
                );
            if (wordKey == null)
            {
                return false;
            }
            if (translation.Count() <= 1)
            {
                return false;
            }

            var translationToRemove = translation.FirstOrDefault
                (
                t => t.Equals(translation,StringComparision.OrdinalIgnoreCase)
                );

            if (translation != null)
            {
                translation.Remove(translationToRemove);
                return true;
            }

            return false;
        }

        public void ShowWords(int page, int pageSize = 10)
        {
            var words = _dictionary.Keys.OrderBy(w => w).ToList();
            int total = words.Count;

            var pageWords = words
                .Skip(page * pageSize)
                .Take(pageSize)
                .ToList();
            Console.WriteLine($"page number{page + 1}");
            Console.WriteLine($"words {page * pageSize + 1} - {Math.Min(page + 1, total)} as {total}");

            foreach(var word in pageWords)
            {
                var translation = _dictionary[word];
            }

        }

        public bool HasWords()
        {
            return _dictionary.Any();
        } 

        public void ShowStatics()
        {
            Console.WriteLine($"All words {_dictionary.Count}");
        }
        {

        }

}
