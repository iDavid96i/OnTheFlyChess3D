using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoardUtils
{
    public static bool[] FIRST_COLUM = initColum(0);
    public static bool[] SECOND_COLUM = initColum(1);
    public static bool[] SEVEN_COLUM = initColum(6);
    public static bool[] EIGHT_COLUM = initColum(7);

    public static bool[] EIGTH_ROW = initRow(0);
    public static bool[] FIRST_ROW = initRow(56);
    public static bool[] SECOND_ROW = initRow(8);
    public static bool[] SEVEN_ROW = initRow(48);


  //  public static string[] ALGEBREIC_NOTATION = initializeAlgebreicNotation();
    // public static Dictionary<string, int> POSITION_TO_COORDINATE = initializePositionToCoordinateMap();
    private static bool[] initColum(int i_colPosition)
    {
        bool[] o_colum = new bool[64];
        do
        {
            o_colum[i_colPosition] = true;
            i_colPosition += 8;

        } while (i_colPosition < 64);

        return o_colum;
    }

    private static bool[] initRow(int i_rowPosition)
    {
        bool[] o_row = new bool[64];

        do
        {
            o_row[i_rowPosition] = true;
            i_rowPosition++;

        }while (i_rowPosition % 8 != 0);

        return o_row;  
    }

    public static bool isValidTile(int i_futureDestination)
    {
        return i_futureDestination >= 0 && i_futureDestination < 64;
    }

 /*   public static int getCoordinateAtPosition(string i_position)
    {
        return POSITION_TO_COORDINATE[i_position];
    }*/

   /* public static int getPositionAtCoordinate(int i_coord)
    {
        return ALGEBREIC_NOTATION[i_coord];
    }*/

}
