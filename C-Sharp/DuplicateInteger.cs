namespace C_Sharp;

public class DuplicateInteger {
    public bool HasDuplicate(int[] nums) {
        for(int i = 0; i < nums.Length; i++){
            for(int j = 0; j < i; j++){
                if (nums[i] == nums[j])
                    return true;
            }
        }
        return false;
    }

    //Better Approach (AI)
    // public bool HasDuplicate(int[] nums) {
    //     var seen = new HashSet<int>();
    //     foreach (int x in nums) {
    //         if (seen.Contains(x)) return true;
    //         seen.Add(x);
    //     }
    //     return false;
    // }
}

