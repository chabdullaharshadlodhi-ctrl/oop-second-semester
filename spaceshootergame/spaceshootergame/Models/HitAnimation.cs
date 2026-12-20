namespace spaceshootergame.Models
{
    public class HitAnimation
    {
        public PictureBox Box { get; }
        private readonly Image[] _frames;
        private readonly int _ticksPerFrame;
        private int _frameIndex = 0;
        private int _tickCounter = 0;

        public HitAnimation(PictureBox box, Image[] frames, int ticksPerFrame = 2)
        {
            Box = box;
            _frames = frames;
            _ticksPerFrame = ticksPerFrame;
            if (_frames.Length > 0)
            {
                Box.Image = _frames[0];
            }
        }

        /// <summary>
        /// Advances the animation by one game tick. Returns true when finished.
        /// </summary>
        public bool Advance()
        {
            _tickCounter++;
            if (_tickCounter < _ticksPerFrame)
            {
                return false;
            }

            _tickCounter = 0;
            _frameIndex++;
            if (_frameIndex >= _frames.Length)
            {
                return true;
            }

            Box.Image = _frames[_frameIndex];
            return false;
        }
    }
}
