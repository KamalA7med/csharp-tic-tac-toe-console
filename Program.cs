using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace X_O_Game
{
    
    internal class Program
    {
        public static char Player1;
        public  static char Player2;
        public static char[,] Grid = new char[3, 3] { {' ',' ',' ' } 
            , { ' ', ' ', ' ' } , 
            { ' ', ' ', ' ' } };
        public static char Winner=' ';
       // public static bool GridFull=false;
        public static  int  ReadTurns()
        {
            Random random = new Random();
             if(random.Next(0, 2)==0)
            {
                Console.WriteLine("Palyer 1 Will Play First ");
                return 0;
            }
            else
            {
                Console.WriteLine("Palyer 2 Will Play First ");
                return 1;
            }

        }
        public static void ReadRoles(int First_Player)
        {
            Console.WriteLine("------------------------");
            Console.WriteLine("Please Choose Roles ");
            if (First_Player==0)
            {
                Console.Write("Player 1 : ");
                 Player1  =Convert.ToChar(  Console.ReadLine().ToUpper());
                 Player2 = (Player1 == 'O') ? 'X' : 'O';
                Console.Write($"Player 2 : {Player2}");
            }
            else
            {
                Console.Write("Player 2 : ");
                 Player2 = Convert.ToChar(Console.ReadLine().ToUpper());
                 Player1 = (Player2 == 'O') ? 'X' : 'O';
                Console.Write($"Player 1 : {Player1}");
            }
        }
       public static void DrawGrid()
        {
            Console.WriteLine("\n\n------------");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write($" {Grid[i,j] } ");
                    if(j<2)
                    {
                        Console.Write("|");
                    }

                }
                Console.WriteLine("\n------------");
            }
           

        }
        public static char getPlayerSumbol(int Turn)
        {
            
            if (Turn == 0)
            {
                return Player1;

            }
            else
            {
                return Player2;
            }

        }
      public static   bool IsGridFull()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (Grid[i, j] == ' ')
                    {
                        return false;
                    }
                }
                

            }
            return true;
        }
       public static void PlayTurn( int turn)
        {
           
            char Val=getPlayerSumbol(turn);
            Console.WriteLine($"{Val} Player Please Enter the : \n");
            Console.Write("Row Number   : ");
           int x=Convert.ToInt32( Console.ReadLine());
            Console.Write("Colum Number : ");
            int y = Convert.ToInt32(Console.ReadLine());
            Grid[--x, --y] = Val;
        }
        public static bool Check_Winner(int Turn)
        {
            char Val = getPlayerSumbol(Turn);
            bool Same_Type = true;
            for (int i = 0; i < 3; i++)
            {
                for(int j = 0;j < 3; j++)
                {
                    if (Grid[i, j] != Val)
                    {
                        Same_Type = false;
                        break;
                    }
                }
                if (!Same_Type)
                {
                    Same_Type = !Same_Type;

                }
                else
                {
                    Winner = Val;
                    return false;
                }
                   
            }

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (Grid[j, i] != Val)
                    {
                        Same_Type = false;
                        break;
                    }
                }
                if (!Same_Type)
                {
                    Same_Type = !Same_Type;

                }
                else
                {
                    Winner =Val;
                    return false;
                }

            }
            for(int i = 0,j=0;i < 3;i++,j++)
            {
                if(Grid[i,j] != Val)
                {
                    Same_Type = false;
                }
            }
            if (!Same_Type)
            {
                Same_Type = !Same_Type;

            }
            else
            {
                Winner = Val;
                return false;
            }

            for (int i = 2, j = 2; i >= 0; i--, j--)
            {
                if (Grid[i, j] != Val)
                {
                    Same_Type = false;
                }
            }
            if (!Same_Type)
            {
                Same_Type = !Same_Type;

            }
            else
            {
                Winner = Val;
                return false;
            }

            return true;
        }
        public static void  StartGame()
        {
           int turn= ReadTurns();
            ReadRoles(turn);
            do
            {
                DrawGrid();
                PlayTurn(turn);
                turn = Convert.ToInt32(! Convert.ToBoolean (turn));
            }while ( Check_Winner(Convert.ToInt32(!Convert.ToBoolean(turn)))&&!IsGridFull());
            DrawGrid();
            if(Winner==' ')
            {
                Console.WriteLine(" No One Wins");
            }
            else
            {
                Console.WriteLine($"The Winner Is {Winner} Palyer");
            }


        }
        static void Main(string[] args)
        {
            StartGame();
           

        }
    }
}
