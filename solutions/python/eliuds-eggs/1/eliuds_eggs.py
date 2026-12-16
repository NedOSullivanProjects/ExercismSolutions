def egg_count(display_value):
    untilZero = display_value
    binaryVal = []
    while(untilZero != 0):
        nextValue = untilZero //2 
        binaryVal.append(untilZero % 2)
        untilZero = nextValue
    numEggs = 0

    for i in range(0, len(binaryVal)):
        if binaryVal[i] == 1:
            numEggs += 1
    return numEggs
    