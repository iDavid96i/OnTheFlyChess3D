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

    public int x = -1; // Coordinate on the board 
    public int y = -1; // Coordinate on the board

    void Start()
    {
        initPieceList();
        TEST_FOR_TRANS_POSITION();
        //initUser();
    }
    private void TEST_FOR_TRANS_POSITION()
    {
        // white first move
     
        transGamePiece(8, 16);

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
        GameObject a = Instantiate(ListObjBlackPieces[0]);
        piecesListHash.Add(8, a);


       /* for(short i = 0, j = 48; i < 16; i++, j++)
        {
            GameObject whiteObjPiece = Instantiate(ListObjWhitePieces[i]);
            GameObject blackObjPiece = Instantiate(ListObjBlackPieces[i]);
            piecesListHash.Add(i, whiteObjPiece);
            piecesListHash.Add(j, blackObjPiece);
        }*/
    }

    private void transGamePiece(short i_source, short i_destintion) 
    {
        
        int[] temp = getIndex(i_destintion);
        piecesListHash[i_source].transform.position = new Vector3(temp[0], 0.5f, temp[1]);
        changeKeyValueOfPieceDictionary(i_source, i_destintion);
    }
    private int[] getIndex(int i_index)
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
