using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TheDarkKnight.Managers
{
    public class MapManager
    {
        public int[,] tilemap;
        public Texture2D textureAtlas;
        // private GameObject _gameObject;

        public MapManager(int[,] tilemap, Texture2D textureAtlas) // , GameObject _gameObject)
        {
            this.tilemap = tilemap;
            this.textureAtlas = textureAtlas;
            // this._gameObject = _gameObject;

        }

        public void DrawMap(
            SpriteBatch _spriteBatch, int[,] _tileMap, Texture2D _textureAtlas, 
            int _displaySizeAsPowerOf2, int _pngRows, int _pngCols, int _pngPixelSize)
        
        {
            // calculate the Power Of two
            _displaySizeAsPowerOf2 = (int)Math.Pow(2, _displaySizeAsPowerOf2);
            
             


            for (var i = 0; i < _tileMap.GetLength(0); i++)
            {
                for (var j = 0; j <  _tileMap.GetLength(1); j++)
                {
                    // The displaying of the Pixels
                    Rectangle _destination = new(
                        j * _displaySizeAsPowerOf2,
                        i * _displaySizeAsPowerOf2,
                        _displaySizeAsPowerOf2,
                        _displaySizeAsPowerOf2
                    );

                    // claculating the symmetry of the PNG, where the input is taken from
                    if (_tileMap[i,j] > -1)
                    {
                        (int, int) _id = (_tileMap[i,j], 0);
                        if (_pngCols < _pngRows)
                        {
                            _id = Helper(_pngRows, _pngCols, _tileMap[i,j]);
                        }
                        else if (_pngCols > _pngRows)
                        {
                            _id = newHelper(_pngCols, _pngRows, _tileMap[i,j]);
                        }
                        Rectangle _source = new(
                            // columns
                            (_id.Item1 % _pngCols) * _pngPixelSize,
                            // lines
                            // correction is done here via correction amount * box size
                            ((_id.Item1 / _pngCols) + (_id.Item2 * _pngCols)) * _pngPixelSize,
                            // size
                            _pngPixelSize,
                            _pngPixelSize);


                        _spriteBatch.Draw(_textureAtlas, _destination, _source, Color.White);
                    }
                }
            }

        }

        // adjusts the symmetry of a PNG and returns the new location (item1)
        // with it´s correction index (item2): 
        private static (int, int) Helper(int Rows, int Cols, int ID)
        {
            // depending on rows > cols
            // amount of pixels
            // calculting one symetrical box
            int _box = Cols * Cols;

            // in wich box is the Pixel
            int _locationInBox = ID / _box;

            ID -= _locationInBox * _box;
            return (ID, _locationInBox);
        }

        private static (int, int) newHelper(int Rows, int Cols, int ID)
        {
            int _box = Rows * Rows;

            // in wich box is the Pixel
            int _locationInBox = ID / _box;

            ID -= _locationInBox * _box;
            return (ID, _locationInBox);
        }
        
    }

}
