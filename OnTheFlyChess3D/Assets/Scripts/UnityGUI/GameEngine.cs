using System.Collections;
using System.Collections.Generic;
using UnityEngine;



// TODO: return the user queue turn

public class GameEngine : MonoBehaviour
{
    // gameObjects init from unity
    public List<GameObject> ListObjWhitePieces;
    public List<GameObject> ListObjBlackPieces;
    public GameObject objTile;

    // control unity objects by code
    private Dictionary<short, GameObject> piecesListHash = new Dictionary<short, GameObject>(32);
    private User user;
    private List<GameObject> ListObjTiles;
    
    // logic Board 
    private Board logicBoard = Board.createStandardBoard();
    //private Tile source; 
    //private Tile destination;

    // Bot 
    MoveStrategy strategy = new MiniMax(3);

    //
    private Queue<PiecesTpye> turnQueue = new Queue<PiecesTpye>();

    public int pointX = -1; // Coordinate on the board 
    public int pointY = -1; // Coordinate on the board
    public bool first = false, second;
   
    void Start()
    {
        initPieceList();
        initializePlayerTurn();
        initGameObjTiles();

        //initUser();
        //MyTimer.startTimer();

        // *** test ***

        //myDestroyGameObj(63);

        //InitializePlayerTurn();
        //startOpeningForBot();

        /*transGamePiece(1, 20);
          transGamePiece(2, 21);
          transGamePiece(4, 22);
          transGamePiece(5, 23);
          transGamePiece(6, 24);
          transGamePiece(7, 26);
          transGamePiece(8, 30);*/


    }



    void Update()
    {
        turnEngine();
    }
    // game Processing
    private void turnEngine()
    {
        if(turnQueue.Peek() == PiecesTpye.White)
        {
            Debug.Log("im in White");
            bothMove();
            turnQueue.Dequeue();
        }
        else if(turnQueue.Peek() == PiecesTpye.User)
        {
            if (MyTimer.getTimer())
            {
                Debug.Log("im in User");
                UpdateMouseCoordinates();
                userMove();

                turnQueue.Dequeue();
                MyTimer.startTimer();
            }
        }
        else if(turnQueue.Peek() == PiecesTpye.Black)
        {
            Debug.Log("im in Black");
            bothMove();
            turnQueue.Dequeue();
        }

        if(turnQueue.Count == 0)
        {
            initializePlayerTurn();
        }
    }
    // user make move
    private void userMove()
    {
        if(pointX >= 0 && pointY >= 0 && pointX < 8 && pointY < 8 && second)
        {

           
        }  
    }

    // Both make move
    private void bothMove()
    {
        // TODO: need to ADD Knowing opening move 

        byte source;
        byte destination;
        Tile destTileForDestroy;

        Move aiMove = strategy.execute(logicBoard);
        MoveTransition transition = logicBoard.currentPlayer().makeMove(aiMove);

        if (transition.getMoveStatus())
        {
            source = (byte)aiMove.getCurrentCoord();
            destination = (byte)aiMove.getDestinationCoor();
            destTileForDestroy = logicBoard.gameBoard[destination];

            logicBoard = transition.getTransitionBoard();
          
            if (destTileForDestroy.isTileOccupied())
            {
                myDestroyGameObj(destination);
            }
            transGamePiece(source, destination);    
        }
        else
        {
            Debug.LogError("transition failed!");
        }
    }
    // define X and Y positoin by Mouse
    // store the X and Y position on the board by click
    // saving the positing on filds:
    // pointX
    // pointX
    private void UpdateMouseCoordinates()
    {
        if (!Camera.main)
            return;

        RaycastHit hit;

        if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out hit, 25.0f, LayerMask.GetMask("Tile", "User")))
        {
            pointX = (int)hit.point.x;
            pointY = (int)hit.point.z;
            if (first)
            {
                second = true;
            }
            first = true;
        }
        else
        {
            pointX = -1;
            pointY = -1;
        }
        
    }
    // queue for turn step
    private void initializePlayerTurn()
    {
        turnQueue.Enqueue(PiecesTpye.White);
        turnQueue.Enqueue(PiecesTpye.User);
        turnQueue.Enqueue(PiecesTpye.Black);
        turnQueue.Enqueue(PiecesTpye.User);
    }
    // init User position
    private void initUser()
    {
        Instantiate(user); 
    }
    // Destroy gameObj piece
    private void myDestroyGameObj(byte i_destintion)
    {
        GameObject removeGameObj = piecesListHash[i_destintion];

        if (piecesListHash[i_destintion].gameObject.layer == LayerMask.NameToLayer("White"))
        {
            ListObjWhitePieces.Remove(removeGameObj);
        } 
        else if(piecesListHash[i_destintion].gameObject.layer == LayerMask.NameToLayer("Black"))
        {
            ListObjBlackPieces.Remove(removeGameObj); 
        }
        piecesListHash.Remove(i_destintion);
        Destroy(removeGameObj);
    }
    // transform gameObj position
    private void transGamePiece(byte i_source, byte i_destintion) 
    {
        int[] transPointsXY = getConvertPoint(i_destintion);
        float transPointY = getYpointByTypePiece(i_source);
        piecesListHash[i_source].transform.position = new Vector3(transPointsXY[0], transPointY, transPointsXY[1]);
        changeKeyValueOfPieceDictionary(i_source, i_destintion);
    }
    // conver point from logic board to points X Y 
    private int[] getConvertPoint(byte i_index)
    {
        return new int[] { i_index / 8, i_index % 8 };
    }
    private float getYpointByTypePiece(byte i_source)
    {
        GameObject pieceByTag = piecesListHash[i_source];

        if(pieceByTag.tag == "Pawn")
        {
            return 0.1f;
        }
        if(pieceByTag.tag == "Rook" || pieceByTag.tag == "King")
        {
            return 0.5f;
        }
        if(pieceByTag.tag == "Knight")
        {
            return 0.544f;
        }
        if(pieceByTag.tag == "Queen")
        {
            return 0.69f;
        }
        if(pieceByTag.tag == "Bishop")
        {
            return 0.46f;
        }

        throw null;
    }
    // change the key (key is the current index where Piece in on the Tile) value of the Dictionary after making move
    private void changeKeyValueOfPieceDictionary(short i_source, short i_destintion)
    {
        GameObject piece = piecesListHash[i_source];
        piecesListHash.Remove(i_source);
        piecesListHash.Add(i_destintion, piece);
        Debug.LogWarning(" src: " + i_source + " dis: " + i_destintion);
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
    // init tiles to connect between  
    private void initGameObjTiles()
    {
        GameObject initTile;
        Vector3 setTilePosition = Vector3.zero;
        float pointY = -0.45f;

        for (byte i = 0; i < 8; i++)
        {
            for(byte j = 0; j < 8; j++ )
            {
                initTile = Instantiate(objTile);
                initTile.transform.position = new Vector3(i, pointY, j);
            }
        }
    }
}
