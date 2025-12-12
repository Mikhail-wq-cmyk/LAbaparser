using System;
using System.Text.RegularExpressions;

namespace TextTokenizerLab
{
    public class TextParser
    {
        
        private static readonly Regex SentenceRegex = new(@"[^.!?]+[.!?]", RegexOptions.Multiline);

     
        private static readonly Regex TokenRegex = new(@"[\w]+|[.,!?;:]", RegexOptions.Multiline);

        public Text Parse(string input)
        {
            var text = new Text();

           
            foreach (Match sentenceMatch in SentenceRegex.Matches(input))
            {
                var sentence = new Sentence();

                foreach (Match tokenMatch in TokenRegex.Matches(sentenceMatch.Value))
                {
                    string token = tokenMatch.Value;

                    if (IsPunctuation(token))
                        sentence.AddToken(new Punctuation(token));
                    else
                        sentence.AddToken(new Word(token));
                }

                text.AddSentence(sentence);
            }

            return text;
        }
        private bool IsPunctuation(string token)
        {
            return Regex.IsMatch(token, @"[.,!?;:]");
        }
    }
}
