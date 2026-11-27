using UnityEngine;
using System;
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
    private float xStart;
    private float xEnd;
    private float tau = 2*Mathf.PI; //unity's mathf doesn't have tau??
    // private int modifier;

    // for the record, calculating x with lerp makes it hard to judge how the waves will look
    // changing that to something consistent or running with odd-looking waves would work better in the future

    void Start(){
        wg = this;
        lineRend.gridSize = new Vector2Int(points, 5);
        lineRend.changePositionCount(points);
        xStart = xLimits.x;
        xEnd = xLimits.y;
        // modifier = (int)Mathf.Round(frequency / movementSpeed);
    }

    void Update(){
        switch (currWaveform){
            case 0:
                drawLine();
                break;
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

    protected internal void drawLine(){
        lineRend.changePositionCount(2);
        lineRend.setPositionNoPush(0, new Vector2(xStart, 0));
        lineRend.setPosition(1, new Vector2(xEnd, 0));
        currWaveform = -1;
    }

    protected internal void drawSawtooth(){
        currWaveform = 1;

        lineRend.changePositionCount(points);
        for (int curr=0; curr < points; curr++){
            float progress = (float)curr/(points-1);
            float x = Mathf.Lerp(xStart, xEnd, progress);
            //https://en.wikipedia.org/wiki/Sawtooth_wave#Applications
            // taking the arctan of a tangent super frequently seems expensive.
            // but it looks better and matches more closely to the sine wave than any of the other things i've tried
            float y = amplitude * Mathf.Atan(Mathf.Tan(Mathf.PI*x*frequency + Time.timeSinceLevelLoad*movementSpeed))/1.5f;
            // if (Mathf.Abs(y) > amplitude){
            //     y = -amplitude;
            // }
            lineRend.setPositionNoPush(curr, new Vector2(x, y));
        }
        lineRend.finishSetPosition();
    }

    protected internal void drawSine(){
        currWaveform = 2;

        lineRend.changePositionCount(points);
        for (int curr=0; curr < points; curr++){
            float progress = (float)curr/(points-1);
            float x = Mathf.Lerp(xStart, xEnd, progress);
            float y = amplitude * Mathf.Sin(x*tau*frequency + Time.timeSinceLevelLoad*movementSpeed);
            lineRend.setPositionNoPush(curr, new Vector2(x, y));
        }
        lineRend.finishSetPosition();
    }

    protected internal void drawSquare(){
        currWaveform = 3;

        lineRend.changePositionCount(points);
        for (int curr=0; curr < points; curr++){
            float progress = (float)curr/(points-1);
            float x = Mathf.Lerp(xStart, xEnd, progress);
            float y = Mathf.Sin(x*tau*frequency + Time.timeSinceLevelLoad*movementSpeed) > 0 ? amplitude : -amplitude;
            lineRend.setPositionNoPush(curr, new Vector2(x, y));
        }
        lineRend.finishSetPosition();
    }
    
    protected internal void drawTriangle(){
        currWaveform = 4;

        lineRend.changePositionCount(points);
        for (int curr=0; curr < points; curr++){
            float progress = (float)curr/(points-1);
            float x = Mathf.Lerp(xStart, xEnd, progress);
            //https://en.wikipedia.org/wiki/Triangle_wave
            // this works but. taking the arcsine of a sine super frequently seems. expensive.
            float y = (2 * amplitude / Mathf.PI) * Mathf.Asin(Mathf.Sin(tau*x*frequency + Time.timeSinceLevelLoad*movementSpeed));
            lineRend.setPositionNoPush(curr, new Vector2(x, y));
        }
        lineRend.finishSetPosition();
    }

    protected internal void increaseFrequency(){
        if (frequency < 10f){
            frequency++;
        }
    }
    protected internal void decreaseFrequency(){
        if (frequency > 1f){
            frequency--;
        }
    }
    protected internal void increaseAmplitude(){
        if (amplitude < 2.4f){
            amplitude += 0.4f;
        }
    }
    protected internal void decreaseAmplitude(){
        if (amplitude > 0.4f){
            amplitude -= 0.4f;
        }
    }
}