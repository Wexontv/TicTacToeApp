using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToeApp
{
    public static class GameStats
    {
        public static int PlayerWins { get; set; } = 0;
        public static int ComputerWins { get; set; } = 0;
        public static int Draws { get; set; } = 0;
    }
}
