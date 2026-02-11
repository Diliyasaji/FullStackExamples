import React from 'react'
import './Hero.css'
import profile from '../../../assets/profile.jpg'

const Hero = () => {
  return (
    <div className = "hero">
        <img src = {profile}/>
        <h1><span>Hey, I'm Diliya Saji</span> </h1>
        <p>Aspiring technology consultant with a passion for problem-solving and continuous learning.</p>
        <div className = "hero-action">
            <div className="hero-connect">Connect with me</div>
        </div>
        
      
    </div>
  )
}

export default Hero
