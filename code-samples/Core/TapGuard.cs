using JuraganBaju.Data;

namespace JuraganBaju.Core
{
    /// <summary>
    /// Ignores taps for a moment after a new card appears. Buttons of two cards can sit on the same spot, so the second
    /// tap of a double tap would otherwise press whatever came up there (found in the PR 45 review: it could lock in a
    /// story choice). Times are seconds from any clock that only goes forward.
    /// </summary>
    public sealed class TapGuard
    {
        private const int NoCard = -1;

        private int _card = NoCard;
        private float _shownAt;

        /// <summary>Call whenever the card is drawn. The wait starts again only when the card is a different one.</summary>
        public void Show(int card, float now)
        {
            if (card != _card)
            {
                _card = card;
                _shownAt = now;
            }
        }

        /// <summary>Forgets the last card, so the next one starts its own wait.</summary>
        public void Reset()
        {
            _card = NoCard;
        }

        public bool Allows(float now)
        {
            return _card != NoCard && now - _shownAt >= GameBalance.StoryTapGuardSeconds;
        }
    }
}
