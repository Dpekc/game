using UnityEngine;

public class BorderFollow : MonoBehaviour
{
    public enum Side { Left, Right, Top, Bottom }
    public Side side;

    void Start()
    {
        float camHeight = Camera.main.orthographicSize * 2f;
        float camWidth = camHeight * Camera.main.aspect;

        Vector3 pos = Vector3.zero;

        switch (side)
        {
            case Side.Left:
                pos = new Vector3(-camWidth / 2f - 0.5f, 0, 0);
                break;
            case Side.Right:
                pos = new Vector3(camWidth / 2f + 0.5f, 0, 0);
                break;
            case Side.Top:
                pos = new Vector3(0, camHeight / 2f + 0.5f, 0);
                break;
            case Side.Bottom:
                pos = new Vector3(0, -camHeight / 2f - 0.5f, 0);
                break;
        }

        transform.position = pos;
    }
}