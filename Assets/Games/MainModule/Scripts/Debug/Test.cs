using System;
using UnityEngine;

namespace Games.MainModule.Scripts
{
    public class Test : MonoBehaviour
    {
        public GameObject dot;
        public EnemyGenerator generator;

        public void Start()
        {
            var posList = RandomPosGenerater.GetRandomPositionsInCircle(5, new Vector2(0, 0), 3);
            foreach (var pos in posList)
            {
                var go = Instantiate(dot, pos, Quaternion.identity);
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.S))
            {
                generator.Setup();
            }
            else if (Input.GetKeyDown(KeyCode.T));
            {
                generator.Pause();
            }
        }
    }
}