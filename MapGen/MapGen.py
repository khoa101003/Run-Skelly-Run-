from enum import Enum
import numpy as np
import random
import time
import json
from json import JSONEncoder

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
    difficultLevel = int(input("DiffcultLevel: "))#0:Easy     1: Medium       2:Hard
    
    return rows, cols, difficultLevel

#Generator ------------------------------------------------------------------------------------------
def gen(cols, rows, difficult):
    if (rows>cols):
        cols += rows
        rows = cols - rows
        cols = cols - rows #lú chưa lú chưa

    #X down, Y right 0 bias
    map  = np.zeros((rows,cols))
    
    startX = random.randint(0, rows-1)
    endX = random.randint(0, rows -1)
    startY = 0
    endY = cols - 1

    #map[startX][startY] = Tile.START_CELL.value
    map[endX][endY] = Tile.END_CELL.value

    turns = random.randint(difficult*difficult, difficult*difficult + difficult)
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
    def find_path(X, Y, direction, remain_turns, preX = -1, preY = -1):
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
                    #print(map)
                    if (tmp == endX and Y == endY):
                        return True
                    if (find_path(tmp, Y, direction ^ 1, remain_turns - 1, sign(X-tmp) + tmp, Y)):
                        return True
                    for x in range(X, tmp, sign(tmp - X)):
                        map[x][Y] = Tile.STATIC_OBSTACLE.value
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
                    #print(map)
                    if (X == endX and tmp == endY):
                        return True
                    if (find_path(X, tmp, direction ^ 1, remain_turns - 1, X, sign(Y - tmp) + tmp)):
                        return True
                    for y in range(Y, tmp, sign(tmp - Y)):
                        map[X][y] = Tile.STATIC_OBSTACLE.value

        return False
    tries = 0
    while(True):
        if (find_path(startX, startY, 0, turns)):
            break
        if (find_path(startX, startY, 1, turns)):
            break
        tries += 1
        if (tries % 5 == 0):
            print(tries)
    #gen random single path

    map[startX][startY] = Tile.START_CELL.value
    
    return map


#Output
#rows, cols, difficult = get_parameters()
rows = 10
cols = 10
difficult = 2
map = gen(rows, cols, difficult)
print(get_Tile_name(map[0][0]))
print(type(map[0][0]))
flat_map = map.flatten().astype(int).tolist()
print(map)
with open('Assets/Data/output.json', 'w') as f:
    json.dump({"grid": flat_map, "rows": rows, "cols" : cols}, f, cls=NumpyEncoder, indent=4)
