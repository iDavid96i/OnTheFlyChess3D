using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface BoardEvaluator 
{
    public int evaluate(Board i_board, int i_depth);
}
