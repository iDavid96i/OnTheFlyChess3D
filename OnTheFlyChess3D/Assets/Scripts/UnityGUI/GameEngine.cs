using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameEngine : MonoBehaviour
{
    // gameObjects
    public List<GameObject> ListObjWhitePieces;
    public List<GameObject> ListObjBlackPieces;
    private Dictionary<short, GameObject> piecesListHash = new Dictionary<short, GameObject>(32);
    private User user;
    
    // logic Board 
    private Board logicBoard = Board.createStandardBoard();
    private Tile source; 
    private Tile destination;


    MoveStrategy strategy = new MiniMax(3);

    private Queue<PiecesTpye> turnQueue = new Queue<PiecesTpye>();

    public int x = -1; // Coordinate on the board 
    public int y = -1; // Coordinate on the board

    void Start()
    {
        initPieceList();
        //initUser();
    }
   


    void Update()
    {
        gameProgress();
    }

    private void gameProgress()
    {
        


    }


    private void initUser()
    {
        Instantiate(user); 
    }

    // init the Dictionary<short, GameObject> PiecesList to get EASY access to UI piece and control them
    private void initPieceList()
    {
        for (short i = 0, j = 48; i < 16; i++, j++)
        {
            GameObject whiteObjPiece = ListObjWhitePieces[i];
            GameObject blackObjPiece = ListObjBlackPieces[i];
            piecesListHash.Add(i, whiteObjPiece);
            piecesListHash.Add(j, blackObjPiece);
        }
    }

    private void transGamePiece(short i_source, short i_destintion) 
    {
        
        int[] temp = getConvertPoint(i_destintion);

        piecesListHash[i_source].transform.position = new Vector3(temp[0], 0.4f, temp[1]);
        changeKeyValueOfPieceDictionary(i_source, i_destintion);
    }
    private int[] getConvertPoint(int i_index)
    {
        return new int[] { i_index / 8, i_index % 8 };
    }

    // change the key (key is the current index where Piece in on the Tile) value of the Dictionary after making move
    private void changeKeyValueOfPieceDictionary(short i_source, short i_destintion)
    {
        GameObject piece = piecesListHash[i_source];
        piecesListHash.Remove(i_source);
        piecesListHash.Add(i_destintion, piece);
    }
}
