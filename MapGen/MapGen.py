from enum import Enum
import numpy as np
import random
import time
import json
from json import JSONEncoder
import sys
import os

#Setup ---------------------------------------------------------------------------------------------
class Tile(Enum):
    STATIC_OBSTACLE = 0
    START_CELL = 1
    END_CELL = 2
    PATH = 3
    STAY_ENEMY = 4
    PATROL_ENEMY = 5 
    ARROW_ENEMY = 6 #4-way attack

random.seed(int(time.time()))
def get_Tile_name (x):
    for i in Tile:
        if (i.value == x):
            return i.name
    return Tile.STATIC_OBSTACLE

class NumpyEncoder(JSONEncoder):
    def default(self, obj):
        if isinstance(obj, np.ndarray):
            return obj.tolist()  # Convert to list
        elif isinstance(obj, np.integer):
            return get_Tile_name(obj)  # Handle numpy integers
        elif isinstance(obj, np.float64):
            return get_Tile_name(obj)  # Handle numpy floats
        return super().default(obj)

#Input ---------------------------------------------------------------------------------------------
def get_parameters():
    rows = int(input("Row: "))
    cols = int(input("Cols: "))
    difficultLevel = int(input("DiffcultLevel: "))#0:Tutorial  1:Eazy   2: Medium   3:Hard    4:????
    
    return rows, cols, difficultLevel

#Generator ------------------------------------------------------------------------------------------
def gen(cols, rows, difficult):
    if (rows>cols):
        cols += rows
        rows = cols - rows
        cols = cols - rows #swap, make sure rows < cols

    #X down, Y right 0 bias
    map  = np.zeros((rows,cols))
    idPathMap = np.zeros((rows, cols)) 
    pathList = list()
    # use for extend to 2 or 3 - wide path
    # static obstacle cell nearby by 1 or 2 consecutive id path can be changed to path cell (extend cell) 
    startX = random.randint(0, rows-1)
    endX = random.randint(0, rows -1)
    startY = 0
    endY = cols - 1
    direction = [(1, 0), (-1, 0), (0, 1), (0, -1)] #down, up, right, left
    eight_direction = [(1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (1, -1), (-1, 1), (-1, -1)]
    #map[startX][startY] = Tile.START_CELL.value
    map[endX][endY] = Tile.END_CELL.value

    turns = max(2, difficult*difficult)
    #gen single path first
    def sign(X):
        if (X==0):
            return 1
        return int(X/abs(X))
    def check_cell_valid(X, Y, lastPath = False):
        return (X<0 or Y<0 or X>=rows or Y>=cols) or map[X][Y] == Tile.STATIC_OBSTACLE.value or (lastPath and map[X][Y] == Tile.END_CELL.value)
    def check_path_valid(curX, curY, nextX, nextY, preX, preY, lastPath = False):
        #check not intersect with previous paths
        maxX = max(curX, nextX)
        minX = min(curX, nextX)
        maxY = max(curY, nextY)
        minY = min(curY, nextY)

        for x in range(minX-1, maxX+2):
            for y in range(minY-1, maxY+2):
                if (x == preX and y==preY):
                    continue
                if (not check_cell_valid(x, y, lastPath)):
                    return False

        return True
    def find_path(X, Y, direction, remain_turns, order, preX = -1, preY = -1):
        if (remain_turns<0):
            return False
        #print(X, Y, direction, remain_turns)
        #diretion = 0 find in horizonal, 1 in vertical
        
        for cnt in range(2 + max(0, 5 - remain_turns)):
            if (direction == 1):
                tmp = random.randint(0, rows-1)
                if (tmp == X):
                    continue
                if (remain_turns <= 1):
                    tmp = endX
                #print(tmp)
                if (check_path_valid(X, Y, tmp, Y, preX, preY, remain_turns == 0)):
                    for x in range(X, tmp, sign(tmp - X)):
                        if (x != endX or Y != endY):
                            map[x][Y] = Tile.PATH.value
                            idPathMap[x][Y] = order
                    #print(map)
                    if (tmp == endX and Y == endY):
                        idPathMap[tmp][Y] = order
                        pathList.append((X, Y, tmp, Y))
                        return True
                    if (find_path(tmp, Y, direction ^ 1, remain_turns - 1, order + 1, sign(X-tmp) + tmp, Y)):
                        pathList.append((X, Y, tmp, Y))
                        return True
                    for x in range(X, tmp, sign(tmp - X)):
                        map[x][Y] = Tile.STATIC_OBSTACLE.value
                        idPathMap[x][Y] = 0
            else:
                tmp = random.randint(0, cols-1)
                if (tmp == Y):
                    continue
                if (remain_turns <= 1):
                    tmp = endY
                #print(tmp)
                if (check_path_valid(X, Y, X, tmp, preX, preY, remain_turns == 0)):
                    for y in range(Y, tmp, sign(tmp - Y)):
                        if (X!=endX or y!=endY):
                            map[X][y] = Tile.PATH.value
                            idPathMap[X][y] = order

                    #print(map)
                    if (X == endX and tmp == endY):
                        idPathMap[X][tmp] = order
                        pathList.append((X, Y, X, tmp))
                        return True
                    if (find_path(X, tmp, direction ^ 1, remain_turns - 1, order + 1, X, sign(Y - tmp) + tmp)):
                        pathList.append((X, Y, X, tmp))
                        return True
                    for y in range(Y, tmp, sign(tmp - Y)):
                        map[X][y] = Tile.STATIC_OBSTACLE.value
                        idPathMap[X][y] = 0

        return False
    
    tries = 0
    while(True):
        if (find_path(startX, startY, 0, turns, 1)):
            break
        if (find_path(startX, startY, 1, turns, 1)):
            break
        tries += 1
        if (tries % 10 == 0):
            if turns>=3:
                turns -= 1
            print(tries)

    #try to extend to 2 or 3 wide paths
    def isInsideMap(x, y):
        return x>=0 and y>=0 and x<rows and y<cols
    def isExtendCell(x, y):
        if not isInsideMap(x, y):
            return False
        nearbyId = []
        if isInsideMap(x+1, y) and idPathMap[x+1][y] != 0:
            nearbyId.append(idPathMap[x+1][y])
        if isInsideMap(x-1, y) and idPathMap[x-1][y] != 0:
            nearbyId.append(idPathMap[x-1][y])
        if isInsideMap(x, y+1) and idPathMap[x][y+1] != 0:
            nearbyId.append(idPathMap[x][y+1])
        if isInsideMap(x, y-1) and idPathMap[x][y-1] != 0:
            nearbyId.append(idPathMap[x][y-1])
        if len(nearbyId) <= 1:
            return True
        if len(nearbyId) == 2:
            if abs(nearbyId[0] - nearbyId[1]) == 1:
                return True
        return False
    def tryExtendPath(x1, y1, x2, y2, size):
        #do something
        coin = random.randint(0, 1)
        availableExtendCells = []
        minX = min(x1, x2)
        maxX = max(x1, x2)
        minY = min(y1, y2)
        maxY = max(y1, y2)
        pathLen = 0
        if (x1 == x2): 
            pathLen = abs(y1 - y2)
            for y in range(minY, maxY + 1):
                if (size == 3 or (size == 2 and coin == 0)) and (isExtendCell(x1 - 1, y)):
                    availableExtendCells.append((x1 - 1, y))
                if (size == 3 or (size == 2 and coin == 1)) and (isExtendCell(x1 + 1, y)):
                    availableExtendCells.append((x1 + 1, y))
        else:
            pathLen = abs(x1 - x2)
            for x in range(minX, maxX + 1):
                if (size == 3 or (size == 2 and coin == 0)) and (isExtendCell(x, y1 - 1)):
                    availableExtendCells.append((x, y1 - 1))
                if (size == 3 or (size == 2 and coin == 1)) and (isExtendCell(x, y1 + 1)):
                    availableExtendCells.append((x, y1 + 1))
        
        if (len(availableExtendCells) >= int(pathLen/2)):
            for i in availableExtendCells:
                x, y = i
                if (map[x][y] == Tile.STATIC_OBSTACLE.value):
                    map[x][y] = Tile.PATH.value
                    idPathMap[x][y] = idPathMap[x1][y1]
            return True
        return False
    def extendRandomPath(size):
        for i in range(20):
            tmp = random.randint(0, len(pathList)-1)
            x1, y1, x2, y2 = pathList[tmp]
            if tryExtendPath(x1, y1, x2, y2, size):
                return True
        return False
    
    if difficult == 0:
        extendNumber = turns
    elif difficult == 1:
        extendNumber = random.randint(int(turns * 0.7), int(turns * 0.8))
    elif difficult > 1:
        extendNumber = random.randint(int(turns / difficult), int(turns /(difficult - 1)))

    for i in range(extendNumber):
        if (difficult>2):
            #no more 3 wide path
            extendRandomPath(2)
        else:
            extendRandomPath(random.randint(2, 3))

    #add enemy cells
    def isOnPath(x, y):
        if not isInsideMap(x, y):
            return False
        if (map[x][y] == Tile.PATH.value):
            return True
        return False
    def isNotOnPath(x, y):
        if not isInsideMap(x, y):
            return False
        if (map[x][y] == Tile.PATH.value or map[x][y] == Tile.START_CELL.value or map[x][y] == Tile.END_CELL.value):
            return False
        return True
    def isValidStayEnemyCell(x, y):
        if not isInsideMap(x, y):
            return False
        cnt = 0
        for dx, dy in eight_direction:
            if isOnPath(x + dx, y + dy):
                cnt += 1
        return cnt >= 5
    def isPathNearby(x, y):
        if not isInsideMap(x, y):
            return False
        #check 4 direction
        for dx, dy in direction:
            if isInsideMap(x + dx, y + dy) and (map[x + dx][y + dy] == Tile.PATH.value or map[x + dx][y + dy] == Tile.START_CELL.value or map[x + dx][y + dy] == Tile.END_CELL.value):
                return True
        return False
    def isVilidPatrolEnemyCell(x, y):
        return isInsideMap(x, y) and isNotOnPath(x, y) and isPathNearby(x, y)
    def addEnemyCell(x, y, enemyType):
        #stay enemy spawn on path or extend path
        #patrol enemy spawn beside path or extend path and not on Path
        #arrow enemy spawn on static obstacle cell
        
        if (isInsideMap(x, y)):
            if (enemyType == Tile.STAY_ENEMY.value):
                if (isValidStayEnemyCell(x, y)):
                    map[x][y] = enemyType
                    return True
            if (enemyType == Tile.PATROL_ENEMY.value):
                if (isVilidPatrolEnemyCell(x, y)):
                    map[x][y] = enemyType
                    return True
            if (enemyType == Tile.ARROW_ENEMY.value):
                if (isNotOnPath(x, y)):
                    map[x][y] = enemyType
                    return True
        return False
    def addEnemyCells(enemyType, count):
        for i in range(count):
            for j in range(10):
                x = random.randint(0, rows-1)
                y = random.randint(0, cols-1)
                if (addEnemyCell(x, y, enemyType)):
                    break
    
    if difficult > 0:
        addEnemyCells(4, int(rows * cols / (30 + 10*(difficult -1)))) #stay enemy
    if difficult > 1:
        addEnemyCells(6, int(rows * cols / (50 + 25*(difficult -1)) )) #arrow enemy
    if difficult > 2:
        addEnemyCells(5, int(rows * cols / (70 + 10*(difficult -1)) )) #patrol enemy
    if difficult > 3:
        addEnemyCells(6, int(rows * cols / 25)) #arrow enemy

    map[startX][startY] = Tile.START_CELL.value
    pathList
    return map, idPathMap, pathList


#Output
#rows, cols, difficult = get_parameters()
if __name__ == "__main__":
    if len(sys.argv) >= 4:
        rows = int(sys.argv[1])
        cols = int(sys.argv[2])
        difficult = int(sys.argv[3])
    else:
        for level in range(1, 21):
            rows = level // 2 + 5
            cols = level // 2 + 5
            difficult = (level + 4) // 6
            while (True):
                map, idPathMap, pathList = gen(rows, cols, difficult)
                cnt = 0
                for i in range(rows):
                    for j in range(cols):
                        if map[i][j] == Tile.STATIC_OBSTACLE.value:
                            cnt += 1
                if (cnt < rows * cols / 2):
                    break
            print(get_Tile_name(map[0][0]))
            print(type(map[0][0]))
            flat_map = map.flatten().astype(int).tolist()
            print(map)
            print(idPathMap)
            print(pathList)
            output_dir = 'Assets/StreamingAssets/Maps'
            os.makedirs(output_dir, exist_ok=True)
            with open('Assets/StreamingAssets/Maps/lvl_' + str(level) + '.json', 'w') as f:
                json.dump({"grid": flat_map, "rows": rows, "cols" : cols}, f, cls=NumpyEncoder, indent=4)
