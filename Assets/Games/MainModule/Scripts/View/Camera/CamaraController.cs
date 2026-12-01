using UnityEngine;

namespace Games.MainModule.Scripts.Carama
{
    public class CamaraController : MonoBehaviour
    {
        public float Left;
        public float Right;
        public float speed;
        private void Update()
        {
            if (Input.GetKey(KeyCode.A))
            {
                float x = transform.position.x - Time.deltaTime * speed;
                x = Mathf.Clamp(x, Left, Right);
                transform.position = new Vector3(x, transform.position.y, transform.position.z);
            }
            else if(Input.GetKey(KeyCode.D))
            {
                float x = transform.position.x + Time.deltaTime * speed;
                x = Mathf.Clamp(x, Left, Right);
                transform.position = new Vector3(x, transform.position.y, transform.position.z);
            }
        }
    }
}
