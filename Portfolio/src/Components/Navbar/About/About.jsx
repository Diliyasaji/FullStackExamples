import React from 'react'
import './About.css'
import theme_img from '../../../assets/theme_img.jpg'   
import profile from '../../../assets/profile.jpg'

const About = () => {
  return (
    <div className='about'>
        <div className='about-title'>
            <h1>About Me</h1>
        </div>
        <div className="about-sections">
            <div className="about-left">
                <img src={profile} alt="profile"/>
            </div>
            <div className="about-right">
                <div className="about-para">
                    <p>Hi, I am Diliya Saji, An enthusiastic developer passionate about creating innovative solutions.</p>
                    <p>I am an associate consultant at Neudesic and have completed my training in App Innovation, Learned React, .Net and Azure.</p>
                </div>
                <div className="about-skills">
                    <div className="about-skill">
                        <p>C#</p>
                        <hr style = {{width: '70%'}}/>
                    </div>
                    <div className="about-skill">
                        <p>python</p>
                        <hr style = {{width: '80%'}}/>
                    </div>
                    <div className="about-skill">
                        <p>React JS</p>
                        <hr style = {{width: '50%'}}/>
                    </div>
                    <div className="about-skill">
                        <p>Javascript</p>
                        <hr style = {{width: '60%'}}/>
                    </div>
                </div>
            </div>
        </div>
    </div>
  )
}

export default About
