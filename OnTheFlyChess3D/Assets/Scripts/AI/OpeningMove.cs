using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpeningMove
{
    private List<Move> whiteOpeningMove;
    private List<Move> blackOpeningMove;
    public OpeningMove(Board i_board)
    {
        whiteOpeningMove = whiteInitListOfMoves(i_board);
        blackOpeningMove = blackInitListOfMoves(i_board);

    }
    public Move getWhiteMove()
    {
        return whiteOpeningMove[0];
    }
    public Move getBlackMove()
    {
        return blackOpeningMove[0];
    }
    private int getRandomMove()
    {
        return Random.Range(0, 2);
    }
    private List<Move> blackInitListOfMoves(Board i_board)
    {
        List<Move> moves = new List<Move>();
        moves.Add(Move.MoveFactory.createMove(i_board, 12, 28));
        //moves.Add(Move.MoveFactory.createMove(i_board, 1, 18));
        //moves.Add(Move.MoveFactory.createMove(i_board, 6, 21));
        return moves;
    }
    private List<Move> whiteInitListOfMoves(Board i_board)
    {
        List<Move> moves = new List<Move>();
        //moves.Add(Move.MoveFactory.createMove(i_board, 55, 36));
        //moves.Add(Move.MoveFactory.createMove(i_board, 57, 42));
        moves.Add(Move.MoveFactory.createMove(i_board, 52, 45));
        return moves;
    }



}
