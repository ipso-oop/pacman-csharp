using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;

namespace Pacman
{
  public class Pacman : Sprite
  {
    public Image _pacmanUp = Image.FromFile("../../images/pacmanUp.gif");
    public Image _PacmanDown = Image.FromFile("../../images/pacmanDown.gif");
    public Image _PacmanRight = Image.FromFile("../../images/pacmanRight.gif");
    public Image _PacmanLeft = Image.FromFile("../../images/pacmanLeft.gif");
  }
}
