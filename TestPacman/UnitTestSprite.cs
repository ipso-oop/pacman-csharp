using Pacman;

namespace TestPacman
{
    [TestClass]
    public class UnitTestSprite
    {
        private static Sprite CreateSprite(int x = 10, int y = 12)
        {
            return new Sprite
            {
                X = x,
                Y = y,
                Angle = 0,
                Wall = 0,
                PrevX = x,
                PrevY = y,
                PrevAngle = 0,
                Mauer = new Mauer()
            };
        }

        private static Mauer CreateMauerWithWallAt(int wallY, int wallX)
        {
            var mauer = new Mauer();
            mauer.Grid[wallY, wallX] = 1;
            return mauer;
        }

        [TestMethod]
        public void TestmoveSpriteLeft()
        {
            //Arrange
            Sprite sprite = CreateSprite(10, 12);

            //Act
            sprite.moveSprite(1);

            //Assert
            Assert.AreEqual(9, sprite.X);
            Assert.AreEqual(12, sprite.Y);
            Assert.AreEqual(1, sprite.Angle);
        }

        [TestMethod]
        public void TestmoveSpriteRight()
        {
            //Arrange
            Sprite sprite = CreateSprite(10, 12);

            //Act
            sprite.moveSprite(2);

            //Assert
            Assert.AreEqual(11, sprite.X);
            Assert.AreEqual(12, sprite.Y);
            Assert.AreEqual(2, sprite.Angle);
        }

        [TestMethod]
        public void TestmoveSpriteUp()
        {
            //Arrange
            Sprite sprite = CreateSprite(10, 12);

            //Act
            sprite.moveSprite(3);

            //Assert
            Assert.AreEqual(10, sprite.X);
            Assert.AreEqual(11, sprite.Y);
            Assert.AreEqual(3, sprite.Angle);
        }

        [TestMethod]
        public void TestmoveSpriteDown()
        {
            //Arrange
            Sprite sprite = CreateSprite(10, 12);

            //Act
            sprite.moveSprite(4);

            //Assert
            Assert.AreEqual(10, sprite.X);
            Assert.AreEqual(13, sprite.Y);
            Assert.AreEqual(4, sprite.Angle);
        }

        [TestMethod]
        public void TestmoveSpriteInvalidAngle_DoesNotChangePosition()
        {
            //Arrange
            Sprite sprite = CreateSprite(10, 12);

            //Act
            sprite.moveSprite(0);

            //Assert
            Assert.AreEqual(10, sprite.X);
            Assert.AreEqual(12, sprite.Y);
            Assert.AreEqual(0, sprite.Angle);
        }

        [TestMethod]
        public void TestmoveSpriteTunnelRight_WrapsToLeft()
        {
            //Arrange: move into tunnel cell (19,10) then wrap to X=0
            Sprite sprite = CreateSprite(18, 10);

            //Act
            sprite.moveSprite(2);

            //Assert
            Assert.AreEqual(0, sprite.X);
            Assert.AreEqual(10, sprite.Y);
        }

        [TestMethod]
        public void TestmoveSpriteTunnelLeft_WrapsToRight()
        {
            //Arrange: move into tunnel cell (0,10) then wrap to X=19
            Sprite sprite = CreateSprite(1, 10);

            //Act
            sprite.moveSprite(1);

            //Assert
            Assert.AreEqual(19, sprite.X);
            Assert.AreEqual(10, sprite.Y);
        }

        [TestMethod]
        public void TestmoveSpriteOutsideTunnel_DoesNotWrap()
        {
            //Arrange
            Sprite sprite = CreateSprite(18, 12);

            //Act
            sprite.moveSprite(2);

            //Assert
            Assert.AreEqual(19, sprite.X);
            Assert.AreEqual(12, sprite.Y);
        }

        [TestMethod]
        public void TestwallDetect_DoesNotChangePosition()
        {
            //Arrange
            Sprite sprite = CreateSprite(10, 12);
            sprite.Mauer = CreateMauerWithWallAt(12, 9);

            //Act
            sprite.wallDetect(1);

            //Assert
            Assert.AreEqual(10, sprite.X);
            Assert.AreEqual(12, sprite.Y);
        }

        [TestMethod]
        public void TestwallDetect_SetsWallWhenNextCellIsWall()
        {
            //Arrange: left of (10,12) is a wall
            Sprite sprite = CreateSprite(10, 12);
            sprite.Mauer = CreateMauerWithWallAt(12, 9);

            //Act
            sprite.wallDetect(1);

            //Assert
            Assert.AreEqual(1, sprite.Wall);
            Assert.AreEqual(1, sprite.Angle);
        }

        [TestMethod]
        public void TestwallDetect_ClearsWallWhenNextCellIsFree()
        {
            //Arrange
            Sprite sprite = CreateSprite(10, 12);
            sprite.Wall = 1;
            sprite.Mauer = new Mauer(); // empty grid => free cells

            //Act
            sprite.wallDetect(1);

            //Assert
            Assert.AreEqual(0, sprite.Wall);
            Assert.AreEqual(1, sprite.Angle);
        }

        [TestMethod]
        public void TestwallDetect_RightDetectsWall()
        {
            //Arrange
            Sprite sprite = CreateSprite(10, 12);
            sprite.Mauer = CreateMauerWithWallAt(12, 11);

            //Act
            sprite.wallDetect(2);

            //Assert
            Assert.AreEqual(1, sprite.Wall);
        }

        [TestMethod]
        public void TestwallDetect_UpDetectsWall()
        {
            //Arrange
            Sprite sprite = CreateSprite(10, 12);
            sprite.Mauer = CreateMauerWithWallAt(11, 10);

            //Act
            sprite.wallDetect(3);

            //Assert
            Assert.AreEqual(1, sprite.Wall);
        }

        [TestMethod]
        public void TestwallDetect_DownDetectsWall()
        {
            //Arrange
            Sprite sprite = CreateSprite(10, 12);
            sprite.Mauer = CreateMauerWithWallAt(13, 10);

            //Act
            sprite.wallDetect(4);

            //Assert
            Assert.AreEqual(1, sprite.Wall);
        }

        [TestMethod]
        public void TestwallDetect_InvalidAngle_ChecksCurrentCell()
        {
            //Arrange: invalid angle keeps (x,y); wall at current cell
            Sprite sprite = CreateSprite(10, 12);
            sprite.Mauer = CreateMauerWithWallAt(12, 10);

            //Act
            sprite.wallDetect(99);

            //Assert
            Assert.AreEqual(1, sprite.Wall);
            Assert.AreEqual(99, sprite.Angle);
        }

        [TestMethod]
        public void TestProperties_GetAndSet()
        {
            //Arrange
            Sprite sprite = new Sprite();
            var mauer = new Mauer();

            //Act
            sprite.X = 5;
            sprite.Y = 7;
            sprite.PrevX = 4;
            sprite.PrevY = 6;
            sprite.Wall = 1;
            sprite.Angle = 2;
            sprite.PrevAngle = 3;
            sprite.Mauer = mauer;
            sprite.Sprites = null;

            //Assert
            Assert.AreEqual(5, sprite.X);
            Assert.AreEqual(7, sprite.Y);
            Assert.AreEqual(4, sprite.PrevX);
            Assert.AreEqual(6, sprite.PrevY);
            Assert.AreEqual(1, sprite.Wall);
            Assert.AreEqual(2, sprite.Angle);
            Assert.AreEqual(3, sprite.PrevAngle);
            Assert.AreSame(mauer, sprite.Mauer);
            Assert.IsNull(sprite.Sprites);
        }

        [TestMethod]
        public void TestmoveSprite_DoesNotChangePrevCoordinates()
        {
            //Arrange
            Sprite sprite = CreateSprite(10, 12);
            sprite.PrevX = 8;
            sprite.PrevY = 9;

            //Act
            sprite.moveSprite(2);

            //Assert
            Assert.AreEqual(8, sprite.PrevX);
            Assert.AreEqual(9, sprite.PrevY);
            Assert.AreEqual(11, sprite.X);
        }
    }
}
