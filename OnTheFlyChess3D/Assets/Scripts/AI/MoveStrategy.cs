using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface MoveStrategy
{
    Move execute(Board i_board);
}
