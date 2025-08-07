using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


/// <summary>
/// Class  ParabolicMovement</c> controls all the Parabolic Launch 
/// calculations, physics and ball movement.
/// </summary>

public class ParabolicMovement : MonoBehaviour
{
    
    [SerializeField] private float totalDistance;
    [SerializeField] private float flightTime;
    [SerializeField] private float initialAngle; 
    
    public TrailRenderer trailRenderer;
    
    public GameObject target;
    public GameObject angle;
    public Sprite flagSprite;
    public Sprite[] ballSprite;
    
    private Rigidbody2D rb;
    private bool inFlight;
    
    [Header("UI Elements")]
    public Slider distanceSlider;
    public Slider timeSlider;
    public Slider angleSlider;
    public Text distanceText;
    public Text timeText;
    public Text angleText;
    
    public TMP_Text timer;
    public TMP_Text posX;
    public TMP_Text posY;
    public TMP_Text velY;
    
    private float currentTime;
    private bool stay;
    private bool isUpdatingValues;
    
    
    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    private void Awake() {
        rb = GetComponent<Rigidbody2D>();
        
        stay = true;
        currentTime = 0f;
        isUpdatingValues = false;
        
        OnGUIValueChanged();
    }
    
    
    /// <summary>
    /// Update is called once per frame.
    /// </summary>
    void Update()
    {   
        if(inFlight){
            currentTime += Time.deltaTime;
            int seconds = Mathf.FloorToInt(currentTime % 60);
            string formatedTime = seconds.ToString("00") + " s";
            timer.text = formatedTime;
            
            posX.text = transform.position.x.ToString("00.00") + " m";
            posY.text = transform.position.y.ToString("00.00") + " m";
            velY.text = rb.velocity.y.ToString("00.00") +  " m/s";
        }
    }
    
    /// <summary>
    /// Launches the ball given the flight time, total distance, and initial angle.
    /// </summary>
    public void LaunchProjectile(){
        if(!inFlight){
            distanceSlider.interactable = false;
            timeSlider.interactable = false;
            angleSlider.interactable = false;
            
            inFlight = true;
            stay = false;
            angle.SetActive(false);
            
            Vector2 targetPos = new Vector2(totalDistance, 0.27f);
            float targetFlightTime = flightTime;
            
            Vector2 initialVel = CalculateVelocity(transform.position, targetPos, targetFlightTime);
            rb.velocity = initialVel;
            StartCoroutine(LineDraw());
        }
    }
    
    /// <summary>
    /// Method   OnGUIValueChanged </c> updates the launch variables given the values on the GUI.
    /// </summary>
    public void OnGUIValueChanged(){
        
        if(!inFlight && !isUpdatingValues){
            
            isUpdatingValues = true;
            
            totalDistance = distanceSlider.value;
            distanceText.text = totalDistance.ToString("00.00") + " m";
            
            flightTime = timeSlider.value;
            timeText.text = flightTime.ToString("00") + " s";
            
            initialAngle = angleSlider.value;
            angleText.text = initialAngle.ToString("00") + " °";
            
            AngleUpdate();
            DistanceUpdate();
            
            distanceSlider.value = Mathf.Clamp(totalDistance, 1, 100);
            distanceText.text = totalDistance.ToString("00.00") + " m";
            
            timeSlider.value = Mathf.Clamp(flightTime, 1, 20);
            timeText.text = flightTime.ToString("00") + "s";
            
            angleSlider.value = Mathf.Clamp(initialAngle, 0, 90);
            angleText.text = initialAngle.ToString("00") + "°";
            
            isUpdatingValues = false;
        }
        
    }
    
    /// <summary>
    /// Detects the ball collision at the <c> totalDistance </c> to change the sprite, spot the ball and show the path results.
    /// </summary>
    /// <param name="other"> Collision component of the floor. </param>
    private void OnCollisionEnter2D(Collision2D other) {
        if(!stay){
            rb.simulated = false;
            inFlight = false;
            posY.text = "00.00 m";
            timer.text = flightTime.ToString("00") + "s";
            posX.text = totalDistance.ToString("00.00") + " m";
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
            transform.rotation = Quaternion.identity;
            GetComponent<SpriteRenderer>().sprite = flagSprite;
        }
    }
    
    /// <summary>
    /// Resets ball position, initial values, ball sprites, and trail renderer once the GUI reset button is pressed.
    /// </summary>
    public void ResetBallPosition(){
        inFlight = false;
        stay = true;
        currentTime = 0f;
        timer.text = "-";
        posX.text = "-";
        posY.text = "-";
        velY.text = "-";
        
        trailRenderer.Clear();
        rb.simulated = false;
         
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;
        transform.position = new Vector2(0,0.27f);
        
        rb.simulated = true;
        angle.SetActive(true);
        GetComponent<SpriteRenderer>().sprite = ballSprite[Random.Range(0, 6)];
        distanceSlider.interactable = true;
        timeSlider.interactable = true;
        angleSlider.interactable = true; 
        
    }
    
    /// <summary>
    /// Coroutine to turn on and turn off the trail renderer to show the ball path.
    /// </summary>
    /// <returns></returns>
    public IEnumerator LineDraw(){
        if(inFlight){
            trailRenderer.emitting = true;
            yield return new WaitForSeconds(0.08f);
            trailRenderer.emitting = false;
            yield return new WaitForSeconds(0.08f);
            StartCoroutine(LineDraw());
        }
        else trailRenderer.emitting = false;
    }
    
    
    /// <summary>
    /// Updates <c> totalDistance </c> when the GUI distance slider changes value.
    /// </summary>
    public void DistanceUpdate(){ 
            //When distance changes, update target position, initial angle vector
            target.transform.position = new Vector2(totalDistance, 0);
            
            Vector2 initialVel = CalculateVelocity(transform.position, new Vector2(totalDistance, 0), flightTime);
            
            initialVel.Normalize();
            
            float launchAngle = Mathf.Atan2(initialVel.y, initialVel.x) * Mathf.Rad2Deg;
            initialAngle = launchAngle;
            angle.transform.rotation = Quaternion.AngleAxis(initialAngle, Vector3.forward);
        
    }
    
    
    /// <summary>
    /// Updates <c> initialAngle </c> when the GUI initial angle slider changes value.
    /// </summary>
    public void AngleUpdate(){
            //When initial angle changes, update angle vector, update target position
            angle.transform.rotation = Quaternion.Euler(0, 0, initialAngle);
            
            Vector2 initialVel = CalculateVelocity(transform.position, new Vector2(totalDistance, 0), flightTime);
            
            float touchDownPos = initialVel.magnitude * Mathf.Cos(initialAngle * Mathf.Deg2Rad) * flightTime;
            
            totalDistance = touchDownPos;
            target.transform.position = new Vector2(totalDistance, 0);
    }
    
    
    /// <summary>
    /// Calculates the initial velocity the ball will need to complete it's path.
    /// </summary>
    /// <param name="origin"> Origin position of the ball. </param> 
    /// <param name="target"> Target position of the ball. </param>
    /// <param name="flightTime"> Total flight time. </param>
    /// <returns> Initial Velocity given distance, flight time and initial angle. </returns>
    public Vector2 CalculateVelocity(Vector2 origin, Vector2 target, float flightTime){
        
        //Define the distance X and Y, first
        Vector2 distance = target - origin;
        Vector2 distanceX = distance;
        distanceX.Normalize();
        distanceX.y = 0;
        
        //Create a float that represent our distance
        float verticalDis = distance.y;
        float horizontalDis = distance.magnitude;
        
        //Inicial Velocities in both axis
        float velX = horizontalDis / flightTime;
        float velY = verticalDis / flightTime + .5f * Mathf.Abs(Physics.gravity.y) * flightTime; 
        
        //Calculate Position
        Vector2 velocity = distanceX * velX;
        velocity.y = velY;
        
        return velocity;
    }


    /// <summary>
    /// Calculates the maximum height the ball will reach during its flight.
    /// </summary>
    /// <param name="flightTime">Total flight time of the ball.</param>
    /// <param name="initialAngle">Initial launch angle of the ball.</param>
    /// <returns>Maximum height reached by the ball.</returns>
    public float CalculateMaxHeight(float flightTime, float initialAngle){
    // Calculate vertical component of initial velocity
    float initialVerticalVel = Mathf.Sin(initialAngle * Mathf.Deg2Rad) * CalculateVelocity(transform.position, new Vector2(totalDistance, 0), flightTime).magnitude;

    // Calculate time to reach maximum height
    float timeToMaxHeight = initialVerticalVel / Mathf.Abs(Physics2D.gravity.y);

    // Calculate maximum height using kinematic equation
    float maxHeight = transform.position.y + initialVerticalVel * timeToMaxHeight - 0.5f * Mathf.Abs(Physics2D.gravity.y) * Mathf.Pow(timeToMaxHeight, 2);

    return maxHeight;
}

}
