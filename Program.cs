//*****************************************************************************
//** 1437. Check If All 1's Are at Least Length K Places Away       leetcode **
//*****************************************************************************
//** A line of ones must keep their space,                                   **
//** No crowding in that binary place.                                       **
//** Track each one’s step, remember the last                                **
//** Too close together, and the test won’t pass.                            **
//*****************************************************************************

bool kLengthApart(int* nums, int numsSize, int k) {
    int coffee = -1000000000;
    for(int i = 0; i < numsSize; i++)
    {
        if(nums[i] == 1)
        {
            if(i - coffee - 1 < k) return 0;
            coffee = i;
        }
    }
    return 1;    
}