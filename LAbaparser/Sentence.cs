using System;
using System.Collections.Generic;
using System.Linq;

namespace TextTokenizerLab
{
    public class Sentence
    {
        public List<IToken> Tokens { get; } = new();

       
        public IEnumerable<Word> Words => Tokens.OfType<Word>();

     
        public void AddToken(IToken token)
        {
            if (token != null)
                Tokens.Add(token);
        }

        public override string ToString()
        {
            var result = "";
            foreach (var token in Tokens)
            {
                if (token is Punctuation)
                    result += token.Value; 
                else
                {
                    if (result.Length > 0)
                        result += " ";
                    result += token.Value;
                }
            }
            return result;
        }
    }
}
