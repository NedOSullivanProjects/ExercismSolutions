def egg_count(display_value):
    until_zero = display_value
    binary_val = []
    while until_zero != 0:
        next_value = until_zero //2 
        binary_val.append(until_zero % 2)
        until_zero = next_value
    num_eggs = 0

    for i in range(0, len(binary_val)):
        if binary_val[i] == 1:
            num_eggs += 1
    return num_eggs
    