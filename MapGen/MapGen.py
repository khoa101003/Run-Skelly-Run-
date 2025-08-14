from enum import Enum
import numpy as np
import random

#Setup ---------------------------------------------------------------------------------------------
class Tile(Enum):
    PATH = 0
    START_CELL = 1
    END_CELL = 2
    STATIC_OBSTACLE = 3
    STAY_ENEMY = 4
    PATROL_ENEMY = 5 
    ARROW_ENEMY = 6 #4-way attack

random.seed(10)


#Input ---------------------------------------------------------------------------------------------
rows = 10
cols = 10
rows = int(input("Row: "))
cols = int(input("Cols: "))
difficultLevel = input("DiffcultLevel: ")#0:Easy     1: Medium       2:Hard

map = np.zeros((rows,cols))

#Generator ------------------------------------------------------------------------------------------


#Output
print(map)








#Output ---------------------------------------------------------------------------------------------
