using UnityEngine;
using System.Collections.Generic;

//https://www.youtube.com/watch?v=6C1NPy321Nk

public class WaveGenerator : MonoBehaviour
{
    public static WaveGenerator wg;
    public UILineRenderer lineRend;
    public int points; //250 looks smooth, but idk how heavyweight that is
    public float amplitude = 1;
    public float frequency = 1;
    public Vector2 xLimits = new Vector2(0,1);
    public float movementSpeed = 1;
    
    private int currWaveform = 0;
    private float tau = 2*Mathf.PI;
    // private int modifier;

    void Start(){
        wg = this;
        lineRend.gridSize = new Vector2Int(points, 5);
        lineRend.changePositionCount(points);
        // modifier = (int)Mathf.Round(frequency / movementSpeed);
    }

    void Update(){
        switch (currWaveform){
            case 1:
                drawSawtooth();
                break;
            case 2:
                drawSine();
                break;
            case 3:
                drawSquare();
                break;
            case 4:
                drawTriangle();
                break;
            default:
                break;
        }
    }

    protected internal void drawSawtooth(){
        currWaveform = 1;
    }

    protected internal void drawSine(){
        currWaveform = 2;
        float xStart = xLimits.x;
        float xEnd = xLimits.y;

        lineRend.changePositionCount(points);
        for (int curr=0; curr < points; curr++){
            float progress = (float)curr/(points-1);
            float x = Mathf.Lerp(xStart, xEnd, progress);
            float y = amplitude * Mathf.Sin(x*tau*frequency + Time.timeSinceLevelLoad*movementSpeed);
            lineRend.setPosition(curr, new Vector2(x, y));
        }
    }

    protected internal void drawSquare(){
        currWaveform = 3;
        float xStart = xLimits.x;
        float xEnd = xLimits.y;

        lineRend.changePositionCount(points);
        for (int curr=0; curr < points; curr++){
            float progress = (float)curr/(points-1);
            float x = Mathf.Lerp(xStart, xEnd, progress);
            float y = Mathf.Sin(x*tau*frequency + Time.timeSinceLevelLoad*movementSpeed) > 0 ? amplitude : -amplitude;
            lineRend.setPosition(curr, new Vector2(x, y));
        }
    }
    
    protected internal void drawTriangle(){
        currWaveform = 4;
    }
}