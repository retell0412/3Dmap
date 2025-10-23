using UnityEngine;

public static class RandomUtil
{
    public static int randFunc(int seed)
    {
        UnityEngine.Random.InitState(seed);
        int rand = UnityEngine.Random.Range(0, 100000);
        return rand;
    }

    public static int RandFunc()
    {
        int rand = UnityEngine.Random.Range(0, 100000);
        return rand;
    }
}
