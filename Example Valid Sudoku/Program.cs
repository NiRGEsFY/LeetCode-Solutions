namespace Example_Valid_Sudoku
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char[][] input = [['.', '.', '.', '.', '5', '.', '.', '1', '.'], 
                              ['.', '4', '.', '3', '.', '.', '.', '.', '.'], 
                              ['.', '.', '.', '.', '.', '3', '.', '.', '1'], 
                              ['8', '.', '.', '.', '.', '.', '.', '2', '.'], 
                              ['.', '.', '2', '.', '7', '.', '.', '.', '.'], 
                              ['.', '1', '5', '.', '.', '.', '.', '.', '.'], 
                              ['.', '.', '.', '.', '.', '2', '.', '.', '.'], 
                              ['.', '2', '.', '9', '.', '.', '.', '.', '.'], 
                              ['.', '.', '4', '.', '.', '.', '.', '.', '.']];

            var valid = IsValidSudoku(input);
        }

        public static bool IsValidSudoku(char[][] board)
        {
            
            for(int i = 0; i < 9; i++)
            {
                string containsChar = "";
                for (int j = 0; j < 9; j++)
                {
                    if (containsChar.Contains(board[i][j]))
                        return false;
                    if (board[i][j] == '.')
                        continue;
                    containsChar += board[i][j];
                }
            }
            for (int i = 0; i < 9; i++)
            {
                string containsChar = "";
                for (int j = 0; j < 9; j++)
                {
                    if (containsChar.Contains(board[j][i]))
                        return false;
                    if (board[j][i] == '.')
                        continue;
                    containsChar += board[j][i];
                }
            }
            for(int i = 0; i < 9; i +=3)
            {
                for(int j = 0; j < 9; j+=3)
                {
                    string containsChar = "";
                    for (int i2 = i; i2 < i + 3; i2++)
                    {
                        for(int j2 = j; j2 < j + 3; j2++)
                        {
                            if (containsChar.Contains(board[i2][j2]))
                                return false;
                            if (board[i2][j2] == '.')
                                continue;
                            containsChar += board[i2][j2];
                        }
                    }
                }
            }
            return true;
        }
    }
}
