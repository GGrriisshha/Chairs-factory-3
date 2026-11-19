namespace Chairs.Visiters
{
    public class Dialogue
    {
        private readonly (string, float)[] _phrases;
        private int _currentPhraseIndex;

        public Dialogue((string, float)[] phrases)
        {
            _phrases = phrases;
        }
        
        public string GetCurrentPhrase() => _phrases[_currentPhraseIndex].Item1;
        public float GetCurrentPhraseCharDuration() => _phrases[_currentPhraseIndex].Item2;

        public bool MoveToNextPhrase()
        {
            if (_currentPhraseIndex == _phrases.Length - 1)
                return true;
            _currentPhraseIndex++;
            return false;
        }
    }
}