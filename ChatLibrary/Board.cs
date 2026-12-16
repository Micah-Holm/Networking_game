using System;
using System.Drawing;
using System.Runtime.CompilerServices;
namespace GameLibrary;

public enum PieceColor {White, Black}
public enum PieceType {Pawn, Rook, Knight, Bishop, Queen, King}
public class Piece
{
	public PieceType type { get; set; }
	public PieceColor color { get; }
	public Piece(PieceType type, PieceColor color)
	{
        this.type = type;
        this.color = color;
	}
};
public class Board
{
	public List<Piece?> BoardList { get; set; }
	public Board()
	{
		this.BoardList = [];
		for(int i = 0; i < 64; i++)
		{
			BoardList.Add(null);
		}
		for(int i = 0; i < 8; i++)
		{
			BoardList[i + 8] = new Piece(PieceType.Pawn, PieceColor.White);
			BoardList[i + 8*6] = new Piece(PieceType.Pawn, PieceColor.Black);
		}
		BoardList[0] = new Piece(PieceType.Rook, PieceColor.White);
		BoardList[1] = new Piece(PieceType.Knight, PieceColor.White);
		BoardList[2] = new Piece(PieceType.Bishop, PieceColor.White);
		BoardList[3] = new Piece(PieceType.Queen, PieceColor.White);
		BoardList[4] = new Piece(PieceType.King, PieceColor.White);
        BoardList[7] = new Piece(PieceType.Rook, PieceColor.White);
        BoardList[6] = new Piece(PieceType.Knight, PieceColor.White);
        BoardList[5] = new Piece(PieceType.Bishop, PieceColor.White);

        BoardList[0 + 56] = new Piece(PieceType.Rook, PieceColor.Black);
        BoardList[1 + 56] = new Piece(PieceType.Knight, PieceColor.Black);
        BoardList[2 + 56] = new Piece(PieceType.Bishop, PieceColor.Black);
        BoardList[3 + 56] = new Piece(PieceType.Queen, PieceColor.Black);
        BoardList[4 + 56] = new Piece(PieceType.King, PieceColor.Black);
        BoardList[7 + 56] = new Piece(PieceType.Rook, PieceColor.Black);
        BoardList[6 + 56] = new Piece(PieceType.Knight, PieceColor.Black);
        BoardList[5 + 56] = new Piece(PieceType.Bishop, PieceColor.Black);

    }

	public Piece? getPieceAtLoc(string loc)
	{
		try
		{
			int row = int.Parse(loc[1].ToString()) - 1;
			int col = loc[0] - 'a';
			return BoardList[row*8 + col];
		} catch (Exception) {
			return null;
		}
	}
	public bool gameOver()
	{
		return false;
	}
	public void printBoard()
	{
		if (BoardList != null)
		{
			for (int i = 8; i > 0; i--)
			{
				string row = "";
				for (int j = 0; j < 8; j++)
				{
					row += BoardList[i * 8 + j];
				}
				Console.WriteLine(row);
			}
		}
	}
}
