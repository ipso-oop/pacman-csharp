using System;
using System.Drawing;
using System.Windows.Forms;

namespace Pacman
{
    public partial class Main : Form
  {
      private Graphics _Paper;
      private SolidBrush _Color = new SolidBrush(Color.Black);
      private int _BlockSize = 25;
      private int _Score = 0;
      private int _Lives = 3;
      private int _Started = 0;
      private int _Level = 1;
      private Random _RandomAngle;
      private Splash _Splash;
      private Mauer _Mauer;
      private Pacman _Pacman;
      private Monster _RedGhost;
      private Monster _GreenGhost;
      private Monster _YellowGhost;

    public Main()
    {
      InitializeComponent();
      _Paper = pctPlayField.CreateGraphics();
      _Mauer = new Mauer();
      _RandomAngle = new Random();
      _Splash = new Splash();
      #region initialize pacman & ghosts
      //pacman
      _Pacman = new Pacman();
      _Pacman.X = 10;
      _Pacman.Y = 12;
      _Pacman.Angle = 0;
      _Pacman.Wall = 0;
      _Pacman.PrevX = 10;
      _Pacman.PrevY = 12;
      _Pacman.Sprites = _Pacman._pacmanUp;
      _Pacman.Mauer = _Mauer;

      //red ghost
      _RedGhost = new Monster();
      _RedGhost.X = 10;
      _RedGhost.Y = 10;
      _RedGhost.Angle = 3;
      _RedGhost.Wall = 0;
      _RedGhost.PrevX = 10;
      _RedGhost.PrevY = 10;
      _RedGhost.PrevAngle = 0;
      _RedGhost.Sprites = Image.FromFile("../../images/ghostRed.png");
      _RedGhost.Mauer = _Mauer;

      //green ghost
      _GreenGhost = new Monster();
      _GreenGhost.X = 11;
      _GreenGhost.Y = 10;
      _GreenGhost.Angle = 3;
      _GreenGhost.Wall = 0;
      _GreenGhost.PrevX = 11;
      _GreenGhost.PrevY = 10;
      _GreenGhost.PrevAngle = 0;
      _GreenGhost.Sprites = Image.FromFile("../../images/ghostGreen.png");
      _GreenGhost.Mauer = _Mauer;
      //yellow ghost
      _YellowGhost = new Monster();
      _YellowGhost.X = 9;
      _YellowGhost.Y = 10;
      _YellowGhost.Angle = 3;
      _YellowGhost.Wall = 0;
      _YellowGhost.PrevX = 9;
      _YellowGhost.PrevY = 10;
      _YellowGhost.PrevAngle = 0;
      _YellowGhost.Sprites = Image.FromFile("../../images/ghostYellow.png");
      _YellowGhost.Mauer = _Mauer;
      #endregion


        }

    public void drawField(int x, int y, int size, SolidBrush kleur, int img)
    {
      
      switch(img)
            {
            case 1:
                    Image dot = Image.FromFile("../../images/dot.jpg");
                    _Paper.DrawImage(dot, x, y, size, size);
                    break;
            case 2:
                    Image wall = Image.FromFile("../../images/wall.png");
                    _Paper.DrawImage(wall, x, y, size, size);
                    break;
            default:
                    _Paper.FillRectangle(kleur, x, y, size, size);
                    break;
            }
    }
    
    private void Main_KeyDown(object sender, KeyEventArgs e)
    {
      if (_Started == 1)
      {
        if (e.KeyData == Keys.Left)
        {
          _Pacman.Angle = 1;
          _Pacman.Sprites = _Pacman._PacmanLeft;
          tmrStep.Enabled = true;

        }

        if (e.KeyData == Keys.Right)
        {
          _Pacman.Angle = 2;
          _Pacman.Sprites = _Pacman._PacmanRight;
          tmrStep.Enabled = true;

        }

        if (e.KeyData == Keys.Up)
        {
          _Pacman.Angle = 3;
          _Pacman.Sprites = _Pacman._pacmanUp;
          tmrStep.Enabled = true;

        }
        if (e.KeyData == Keys.Down)
        {
          _Pacman.Angle = 4;
          _Pacman.Sprites = _Pacman._PacmanDown;
          tmrStep.Enabled = true;

        }

        

        if (e.KeyData == Keys.P)
        {
          if (tmrStep.Enabled == true)
          {
            tmrStep.Enabled = false;

            lblPause.Visible = true;
          }
          else
          {
            lblPause.Visible = false;
            tmrStep.Enabled = true;
            drawGrid();

          }
        }
      }
    }

    private void tmrStep_Tick(object sender, EventArgs e)
    {
      getOldSteps();

      //keep current angle
      _RedGhost.PrevAngle = _RedGhost.Angle;
      _GreenGhost.PrevAngle = _GreenGhost.Angle;
      _YellowGhost.PrevAngle =_YellowGhost.Angle;

      //check for walls
      _Pacman.wallDetect(_Pacman.Angle);
      _GreenGhost.wallDetect(_GreenGhost.Angle);
      _RedGhost.wallDetect(_RedGhost.Angle);
      _YellowGhost.wallDetect(_YellowGhost.Angle);

      // wall test _Pacman
      if (_Pacman.Wall == 1)
      { label1.Text = "Wall " + _Pacman.X + " " +  _Pacman.Y + " " + _Pacman.Angle;
      
      }
      else
      {
        _Pacman.moveSprite(_Pacman.Angle);
      }
      loseLife(); 
      //wall test ghosts
      while (_RedGhost.Wall == 1)
      {
        _RedGhost.Angle = _RandomAngle.Next(1, 5);
        _RedGhost.wallDetect(_RedGhost.Angle);
      }

      while (_GreenGhost.Wall == 1)
      {
        _GreenGhost.Angle = _RandomAngle.Next(1, 5);
        _GreenGhost.wallDetect(_GreenGhost.Angle);
      }

      while (_YellowGhost.Wall == 1)
      {
        _YellowGhost.Angle = _RandomAngle.Next(1, 5);
        _YellowGhost.wallDetect(_YellowGhost.Angle);
      }
      
      _RedGhost.moveSprite(_RedGhost.Angle);
      _GreenGhost.moveSprite(_GreenGhost.Angle);
      _YellowGhost.moveSprite(_YellowGhost.Angle);

      eraseSteps(_GreenGhost.PrevX, _GreenGhost.PrevY);
      eraseSteps(_RedGhost.PrevX, _RedGhost.PrevY);
      eraseSteps(_YellowGhost.PrevX, _YellowGhost.PrevY);
      eraseSteps(_Pacman.PrevX, _Pacman.PrevY);

      drawSprites(_Pacman.X,  _Pacman.Y, _RedGhost.X, _RedGhost.Y, _GreenGhost.X, _GreenGhost.Y, _YellowGhost.X, _YellowGhost.Y);
      loseLife();
      scoreCount();
      countDots();
    }
   

    private void drawGrid()
    {
      int xPos = 0;
      int yPos = 0;
      int row = 0;
      int col = 0;
      for (int i = 0; i < _Mauer.Grid.Length; i++)
      {
        if (i % 20 == 0 && i != 0) // is de rij langer dan 20, nieuwe rij...
        {
          row += 1;
          col = 0;
        }
        xPos = col * _BlockSize;
        yPos = row * _BlockSize;

        if (_Mauer.Grid[row, col] == 0)
        {
          _Color.Color = Color.White;
          drawField(xPos, yPos, _BlockSize, _Color, 1);
        }
        else
        {
          if (_Mauer.Grid[row, col] == 1)
          {
            _Color.Color = Color.Blue;
            drawField(xPos, yPos, _BlockSize, _Color, 2);
          }
          else
          {
            _Color.Color = Color.Black;
            drawField(xPos, yPos, _BlockSize, _Color, 0);
          }
        }
        col += 1;
      }
    }
    private void drawSprites(int pX, int pY, int grX, int grY, int ggX, int ggY, int gyX,int gyY)
    {
      pX = pX * _BlockSize;
      pY = pY * _BlockSize;
      grX = grX * _BlockSize;
      grY = grY * _BlockSize;
      ggX = ggX * _BlockSize;
      ggY = ggY * _BlockSize;
      gyX = gyX * _BlockSize;
      gyY = gyY * _BlockSize;
     // drawGrid();
      _Paper.DrawImage(_Pacman.Sprites, pX, pY, _BlockSize, _BlockSize);
      _Paper.DrawImage(_RedGhost.Sprites, grX, grY, _BlockSize, _BlockSize);
      _Paper.DrawImage(_GreenGhost.Sprites, ggX, ggY, _BlockSize, _BlockSize);
      _Paper.DrawImage(_YellowGhost.Sprites, gyX, gyY, _BlockSize, _BlockSize);
    }


    private void scoreCount()
    {
      if (_Mauer.Grid[ _Pacman.Y, _Pacman.X] == 0)
      {
        _Score += 5;
        lblScore.Text = Convert.ToString(_Score);
        _Mauer.Grid[ _Pacman.Y, _Pacman.X] = 2;
      }
    }

    private void loseLife() 
    {
      if ((_Pacman.X == _RedGhost.X) && ( _Pacman.Y == _RedGhost.Y) || (_Pacman.X == _GreenGhost.X) && ( _Pacman.Y == _GreenGhost.Y)
          || (_Pacman.X == _YellowGhost.X) && ( _Pacman.Y == _YellowGhost.Y))
      {
        _Lives -= 1;
        
      }
      if (_Lives == 0)
      {
        _Level = 1;
        tmrStep.Enabled = false;
        MessageBox.Show("You score is: " + _Score, "Game Over...");
        resetProgress();
        _Paper.Clear(Color.Black);
        resetField();
      }
      lblLivesCount.Text = Convert.ToString(_Lives);
    }


    private void countDots()
    {
      int countDot = 0;
      for (int i = 0; i < 20; i++)
      {
        for (int j = 0; j < 20; j++)
        {
          
          if (_Mauer.Grid[i, j] == 0)
          {
            countDot += 1;
          }
        }
      }
      if (countDot == 0)
      {
      tmrStep.Enabled = false;
      _Level += 1;
        resetField();
      }
    }

    private void resetProgress()
    {
      _Lives = 3;
      _Score = 0;
      lblLivesCount.Text = Convert.ToString(_Lives);
      lblScore.Text = Convert.ToString(_Score);
    }

    private void resetField()
    {
      setGrid();
      _Pacman.Angle = 1;
      _Pacman.X = 10;
      _Pacman.Y = 12;
      _RedGhost.X = 10;
      _RedGhost.Y = 10;
      _RedGhost.Angle = 3;
      _GreenGhost.Angle = 3;
      _YellowGhost.Angle = 3;
      _GreenGhost.X = 11;
      _GreenGhost.Y = 10;
      _YellowGhost.X = 9;
      _YellowGhost.Y = 10;
      drawGrid();
      _Pacman.Sprites = _Pacman._PacmanLeft;
      
      drawSprites(_Pacman.X, _Pacman.Y, _RedGhost.X, _RedGhost.Y, _GreenGhost.X, _GreenGhost.Y, _YellowGhost.X, _YellowGhost.Y);
    }

    private void getOldSteps()
    {
      _Pacman.PrevX = _Pacman.X;
      _Pacman.PrevY =  _Pacman.Y;
      _GreenGhost.PrevX = _GreenGhost.X;
      _GreenGhost.PrevY = _GreenGhost.Y;
      _RedGhost.PrevX = _RedGhost.X;
      _RedGhost.PrevY = _RedGhost.Y;
      _YellowGhost.PrevX = _YellowGhost.X;
      _YellowGhost.PrevY = _YellowGhost.Y;
    }

    private void eraseSteps(int x, int y)
    {
     int z = x * _BlockSize;
     int q = y * _BlockSize;
      switch (_Mauer.Grid[y,x])
      {
        case 0:
          Image dot = Image.FromFile("../../images/dot.jpg");
          _Paper.DrawImage(dot, z, q, _BlockSize, _BlockSize);
          break;
        case 1:
          Image wall = Image.FromFile("../../images/wall.png");
          _Paper.DrawImage(wall, z, q, _BlockSize, _BlockSize);
          break;
        case 2:
          _Color = new SolidBrush(Color.Black);
          _Paper.FillRectangle(_Color, z, q, _BlockSize, _BlockSize);
          break;
        default:
          break;
      }
    } 

    private void lblHelp_Click(object sender, EventArgs e)
    {
      Help frm = new Help();
      frm.ShowDialog();
    }  // Helpfunction




    private void Main_Shown(object sender, EventArgs e)
    {
      this.Hide();
      tmrSplash.Start();
      tmrSplash.Enabled = true;
      _Splash.Show();
    }

    private void tmrSplash_Tick_1(object sender, EventArgs e)
    {
      _Splash.Close();
      this.Show();
      tmrSplash.Stop();
    }



    private void Main_Load(object sender, EventArgs e)
    {
      setGrid();
    }

    private void lblStart_Click_1(object sender, EventArgs e)
    {
      //setGrid();
      tmrStep.Enabled = false;
     // drawGrid();
      resetField();
      resetProgress();
      _Pacman.Sprites = _Pacman._PacmanLeft;
      drawSprites(_Pacman.X, _Pacman.Y, _RedGhost.X, _RedGhost.Y, _GreenGhost.X, _GreenGhost.Y, _YellowGhost.X, _YellowGhost.Y);
      _Started = 1;
    }
    private void setGrid()
    {
      if (_Level % 2 == 0)
      {
        for (int x = 0; x < 20; x++)
        {
          for (int y = 0; y < 20; y++)
          { _Mauer.Grid[x, y] = _Mauer.Grid2[x, y]; }
        }
      }
      else
      {
        for (int x = 0; x < 20; x++)
        {
          for (int y = 0; y < 20; y++)
          { _Mauer.Grid[x, y] = _Mauer.Grid1[x, y]; }
        }
      }
    
    }
  }
}
