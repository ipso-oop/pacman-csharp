using System.Drawing;

namespace Pacman
{
    public class Sprite
    {
        private int _X;
        private int _Y2;
        private int _PrevX;
        private int _PrevY;
        private int _Wall;
        private int _Angle_changed;
        private int _PrevAngle;
        private Image _SpriteImage;
        private Mauer _Mauer;


        public int X
        {
            get { return _X; }
            set { _X = value; }
        }
        public int Y
        {
            get { return _Y2; }
            set { _Y2 = value; }
        }

        public int PrevX
        {
            get { return _PrevX; }
            set { _PrevX = value; }
        }


        public int PrevY
        {
            get { return _PrevY; }
            set { _PrevY = value; }
        }


        public int Wall
        {
            get { return _Wall; }
            set { _Wall = value; }
        }

        public Mauer Mauer
        {
            get { return _Mauer; }
            set { _Mauer = value; }
        }

        public int PrevAngle
        {
            get { return _PrevAngle; }
            set { _PrevAngle = value; }
        }
        public int Angle
        {
            get { return _Angle_changed; }
            set { _Angle_changed = value; }
        }


        public Image Sprites
        {
            get { return _SpriteImage; }
            set { _SpriteImage = value; }
        }

        public void moveSprite(int angle)
        {
            _Angle_changed = angle;

            switch (angle)
            {
                case 1: //Left 
                    _X -= 1;
                    break;
                case 2: //right
                    _X += 1;
                    break;
                case 3: //up 
                    _Y2 -= 1;
                    break;
                case 4: //Down
                    _Y2 += 1;
                    break;
                default:
                    break;
            }

            if ((_X == 19) && (_Y2 == 10))
            {
                _X = 0;
            }
            else
            {
                if ((_X == 0) && (_Y2 == 10))
                {
                    _X = 19;
                }
            }
        }


        public void wallDetect(int angle) //simulatie maken van een toekomstige stap
        {

            _Angle_changed = angle;

            int x = _X;
            int y = _Y2; 

            switch (angle)
            {
                case 1: //Left
                    x -= 1;
                    break;
                case 2: //right
                    x += 1;
                    break;
                case 3: //up
                    y -= 1;
                    break;
                case 4: //Down
                    y += 1;
                    break;
                default:
                    break;
            }

                if (_Mauer.Grid[y, x] == 1)
                {
                    _Wall = 1;
                }
                else
                {
                    _Wall = 0;
                }
            
           
        }
    }
}
