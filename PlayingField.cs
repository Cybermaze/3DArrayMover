namespace _3DArrayMover
{
    internal enum Direction
    {
        East,
        Down,
        Inline,
        North,
        South,
        Up,
        West
    }

    internal enum FieldType
    {
        Empty,
        Boulder,
        Player,
        Monster
    }

    internal static class PlayingField
    {
        private static readonly FieldType[,,] fieldsArray = new FieldType[6, 10, 10];
        private static readonly int fieldsDepth = fieldsArray.GetLength(0);
        private static readonly int fieldsHeight = fieldsArray.GetLength(1);
        private static readonly int fieldsWidth = fieldsArray.GetLength(2);
        private static readonly int lineWidth = 120;
        private static bool monsterDestroyedBoulder;
        private static bool monsterEnraged;
        private static int monsterStuck;
        private static int monsterX;
        private static int monsterY;
        private static int monsterZ;
        private static readonly int numberOfFieldsPerRow = lineWidth / ((fieldsWidth * 2) + 4);
        private static readonly int numberOfRows = (int) Math.Ceiling((double) fieldsDepth / numberOfFieldsPerRow);
        private static int playerX;
        private static int playerY;
        private static int playerZ;
        private static readonly Random random = new();
        private static readonly int rowHeight = fieldsHeight + 2;

        public static bool DidMonsterDestroyBoulder()
        {
            return monsterDestroyedBoulder;
        }

        public static string DrawPlayingField()
        {
            string returnString = string.Empty;
            int numberOfFieldsForCurrentRow;
            int startField;

            for (int rowNumber = 1; rowNumber <= numberOfRows; rowNumber++)
            {
                // For every row of fields it is necessary to draw between 1 and 'numberOfFieldsPerRow' fields
                if (rowNumber == numberOfRows)
                {
                    // Calculate the remaining number of fields for the last row
                    numberOfFieldsForCurrentRow = fieldsDepth - (numberOfFieldsPerRow * (rowNumber - 1));
                }
                else
                {
                    // Full row
                    numberOfFieldsForCurrentRow = numberOfFieldsPerRow;
                }

                // Calculate start field
                startField = numberOfFieldsPerRow * (rowNumber - 1);

                // Draw the row line by line
                for (int line = 1; line <= rowHeight; line++)
                {
                    // Draw the line with 'numberOfFieldsForCurrentRow' starting from 'startField'
                    for (int i = 0; i < numberOfFieldsForCurrentRow; i++)
                    {
                        if (line == 1)
                        {
                            // Draw top border line
                            returnString += DrawTopBorder(startField + i) + " ";
                        }
                        else if (line == rowHeight)
                        {
                            // Draw bottom border line
                            returnString += DrawBottomBorder() + " ";
                        }
                        else
                        {
                            // Draw main playing field line
                            returnString += DrawMainFieldLine(startField + i, line - 2) + " ";
                        }
                    }

                    // End the line
                    returnString += "\n";
                }

                // End of the row
                returnString += "\n";
            }

            return returnString;
        }

        private static string DrawBottomBorder()
        {
            string returnString = string.Empty;

            for (int i = 0; i < (fieldsWidth * 2) + 3; i++)
            {
                returnString += "=";
            }

            return returnString;
        }

        private static string DrawMainFieldLine(int depth, int row)
        {
            bool collision = MonsterAtePlayer();
            string returnString = string.Empty;

            // Start of row
            returnString += "||";

            for (int col = 0; col < fieldsWidth; col++)
            {
                switch (fieldsArray[depth, row, col])
                {
                    case FieldType.Empty:
                        returnString += " |";
                        break;
                    case FieldType.Boulder:
                        returnString += "B|";
                        break;
                    case FieldType.Player:
                        returnString += collision ? "@|" : "X|";
                        break;
                    case FieldType.Monster:
                        returnString += collision ? "@|" : "M|";
                        break;
                }
            }

            // End of row
            returnString += "|";

            return returnString;
        }

        private static string DrawTopBorder(int depth)
        {
            string returnString = string.Empty;

            for (int i = 0; i < (fieldsWidth * 2) + 1; i++)
            {
                if (i == 0)
                {
                    returnString += "L" + (depth < 10 ? "0" + depth : depth);
                }
                else
                {
                    returnString += "=";
                }
            }

            return returnString;
        }

        public static void InitializePlayingField()
        {
            int counter, numberOfBoulders, tryX, tryY;

            // Clear fieldsArray (needed for game restart)
            for (int layer = 0; layer < fieldsDepth; layer++)
            {
                for (int row = 0; row < fieldsHeight; row++)
                {
                    for (int col = 0; col < fieldsWidth; col++)
                    {
                        fieldsArray[layer, row, col] = FieldType.Empty;
                    }
                }
            }

            // Add player start position at 0, 0 on layer 0
            playerX = 0;
            playerY = 0;
            playerZ = 0;

            fieldsArray[playerZ, playerY, playerX] = FieldType.Player;

            // Add monster start position in lower right corner of last layer
            monsterX = fieldsWidth - 1;
            monsterY = fieldsHeight - 1;
            monsterZ = fieldsDepth - 1;

            fieldsArray[monsterZ, monsterY, monsterX] = FieldType.Monster;

            // Let's add a random number of boulders per layer
            for (int layer = 0; layer < fieldsDepth; layer++)
            {
                // Pick a random number up to 50% of field size
                numberOfBoulders = random.Next(0, (fieldsWidth * fieldsHeight / 2));
                counter = 0;

                while (counter < numberOfBoulders)
                {
                    // Pick a random X and Y coordinate
                    tryX = random.Next(0, fieldsWidth);
                    tryY = random.Next(0, fieldsHeight);

                    // Check if coordinate is empty
                    if (fieldsArray[layer, tryY, tryX] == FieldType.Empty)
                    {
                        // Add boulder and count up so we reach our goal eventually
                        fieldsArray[layer, tryY, tryX] = FieldType.Boulder;
                        counter++;
                    }
                }
            }
        }

        public static bool MonsterAtePlayer()
        {
            // If monster and player is in the same position, it is eating time
            return monsterX == playerX && monsterY == playerY && monsterZ == playerZ;
        }

        public static void MoveMonster()
        {
            bool monsterMoved = false;

            if (MonsterAtePlayer())
            {
                // Monster is already happy, do nothing
                monsterMoved = true;
            }
            else
            {
                // Monster wants to hunt player

                // Check if player is within monster's reach, meaning there is absolute 1 in difference on excactly one axis
                if (
                    (Math.Abs(monsterX - playerX) == 1 && monsterY - playerY == 0 && monsterZ - playerZ == 0) ||
                    (monsterX - playerX == 0 && Math.Abs(monsterY - playerY) == 1 && monsterZ - playerZ == 0) ||
                    (monsterX - playerX == 0 && monsterY - playerY == 0 && Math.Abs(monsterZ - playerZ) == 1)
                )
                {
                    // Player is within monster's reach, so move to player
                    monsterMoved = TryMoveMonster(playerX, playerY, playerZ);
                }
                else
                {
                    // Player is out of monster's reach, move monster towards player

                    // Calculate absolute distance for each axis
                    int distanceX = Math.Abs(monsterX - playerX);
                    int distanceY = Math.Abs(monsterY - playerY);
                    int distanceZ = Math.Abs(monsterZ - playerZ);

                    // Calculate direction for each axis
                    Direction xAxis = monsterX - playerX == 0 ? Direction.Inline : monsterX - playerX > 0 ? Direction.West : Direction.East;
                    Direction yAxis = monsterY - playerY == 0 ? Direction.Inline : monsterY - playerY > 0 ? Direction.North : Direction.South;
                    Direction zAxis = monsterZ - playerZ == 0 ? Direction.Inline : monsterZ - playerZ > 0 ? Direction.Up : Direction.Down;

                    // Try to decrease the largest distance first
                    if (distanceX > distanceY && distanceX > distanceZ)
                    {
                        // X-axis has largest distance, try moving monster on that axis
                        monsterMoved = TryMoveMonster(xAxis == Direction.West ? monsterX - 1 : monsterX + 1, monsterY, monsterZ);
                    }
                    else if (distanceY > distanceX && distanceY > distanceZ)
                    {
                        // Y-axis has largest distance, try moving monster on that axis
                        monsterMoved = TryMoveMonster(monsterX, yAxis == Direction.North ? monsterY - 1 : monsterY + 1, monsterZ);
                    }
                    else if (distanceZ > distanceX && distanceZ > distanceY)
                    {
                        // Z-axis has largest distance, try moving monster on that axis
                        monsterMoved = TryMoveMonster(monsterX, monsterY, zAxis == Direction.Up ? monsterZ - 1 : monsterZ + 1);
                    }

                    if (!monsterMoved)
                    {
                        // Monster is not moved yet, either no axis had the largest distance or the "best" move was invalid
                        // Let's try the X-axis first if there is a direction
                        if (xAxis != Direction.Inline)
                        {
                            monsterMoved = TryMoveMonster(xAxis == Direction.West ? monsterX - 1 : monsterX + 1, monsterY, monsterZ);
                        }
                    }

                    if (!monsterMoved)
                    {
                        // Monster is still not moved on the X-axis
                        // Let's try the Y-axis if there is a direction
                        if (yAxis != Direction.Inline)
                        {
                            monsterMoved = TryMoveMonster(monsterX, yAxis == Direction.North ? monsterY - 1 : monsterY + 1, monsterZ);
                        }
                    }

                    if (!monsterMoved)
                    {
                        // Monster is still not moved on the X or Y-axis
                        // Let's try the Z-axis if there is a direction
                        if (zAxis != Direction.Inline)
                        {
                            monsterMoved = TryMoveMonster(monsterX, monsterY, zAxis == Direction.Up ? monsterZ - 1 : monsterZ + 1);
                        }
                    }
                }
            }

            if (monsterMoved)
            {
                // Monster is happy, so reset monsterEnraged and monsterStuck
                monsterEnraged = false;
                monsterStuck = 1;
            }
            else
            {
                // If monster did not move, increment monsterStuck
                monsterStuck++;
            }

            if (monsterStuck == 10)
            {
                // Monster is enraged
                monsterEnraged = true;
            }
        }

        public static void MovePlayerLayerDown()
        {
            // First check that the move is valid
            if (playerZ + 1 < fieldsDepth && fieldsArray[playerZ + 1, playerY, playerX] != FieldType.Boulder)
            {
                // Valid, let's remove the player from old position
                fieldsArray[playerZ, playerY, playerX] = FieldType.Empty;
                // Update player position
                playerZ++;
                // Insert player in new position
                fieldsArray[playerZ, playerY, playerX] = FieldType.Player;
            }
        }

        public static void MovePlayerLayerUp()
        {
            // First check that the move is valid
            if (playerZ - 1 > -1 && fieldsArray[playerZ - 1, playerY, playerX] != FieldType.Boulder)
            {
                // Valid, lets remove the player from old position
                fieldsArray[playerZ, playerY, playerX] = FieldType.Empty;
                // Update player position
                playerZ--;
                // Insert player in new position
                fieldsArray[playerZ, playerY, playerX] = FieldType.Player;
            }
        }

        public static void MovePlayerDown()
        {
            // First check that the move is valid
            if (playerY + 1 < fieldsHeight && fieldsArray[playerZ, playerY + 1, playerX] != FieldType.Boulder)
            {
                // Valid, lets remove the player from old position
                fieldsArray[playerZ, playerY, playerX] = FieldType.Empty;
                // Update player position
                playerY++;
                // Insert player in new position
                fieldsArray[playerZ, playerY, playerX] = FieldType.Player;
            }
        }

        public static void MovePlayerLeft()
        {
            // First check that the move is valid
            if (playerX - 1 > -1 && fieldsArray[playerZ, playerY, playerX - 1] != FieldType.Boulder)
            {
                // Valid, lets remove the player from old position
                fieldsArray[playerZ, playerY, playerX] = FieldType.Empty;
                // Update player position
                playerX--;
                // Insert player in new position
                fieldsArray[playerZ, playerY, playerX] = FieldType.Player;
            }
        }

        public static void MovePlayerRight()
        {
            // First check that the move is valid
            if (playerX + 1 < fieldsWidth && fieldsArray[playerZ, playerY, playerX + 1] != FieldType.Boulder)
            {
                // Valid, lets remove the player from old position
                fieldsArray[playerZ, playerY, playerX] = FieldType.Empty;
                // Update player position
                playerX++;
                // Insert player in new position
                fieldsArray[playerZ, playerY, playerX] = FieldType.Player;
            }
        }

        public static void MovePlayerUp()
        {
            // First check that the move is valid
            if (playerY - 1 > -1 && fieldsArray[playerZ, playerY - 1, playerX] != FieldType.Boulder)
            {
                // Valid, lets remove the player from old position
                fieldsArray[playerZ, playerY, playerX] = FieldType.Empty;
                // Update player position
                playerY--;
                // Insert player in new position
                fieldsArray[playerZ, playerY, playerX] = FieldType.Player;
            }
        }

        private static bool TryMoveMonster(int tryX, int tryY, int tryZ)
        {
            // If monster is enraged it will destroy the boulder, otherwise it will respect the boulder
            if (monsterEnraged || fieldsArray[tryZ, tryY, tryX] != FieldType.Boulder)
            {
                // Move is valid, so move monster

                // Check if monster destroys a boulder
                if (monsterEnraged && fieldsArray[tryZ, tryY, tryX] == FieldType.Boulder)
                {
                    monsterDestroyedBoulder = true;
                }
                else
                {
                    monsterDestroyedBoulder = false;
                }

                // Remove monster from old postion
                fieldsArray[monsterZ, monsterY, monsterX] = FieldType.Empty;
                // Update monster's position
                monsterX = tryX;
                monsterY = tryY;
                monsterZ = tryZ;
                // Insert monster on new position
                fieldsArray[monsterZ, monsterY, monsterX] = FieldType.Monster;

                return true;
            }

            // If we get to here then move is invalid
            return false;
        }
    }
}
