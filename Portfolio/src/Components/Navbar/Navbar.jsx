import React from 'react'
import './Navbar.css'
import logo from '../../assets/logo.jpg'

const Navbar = () => {
  return (
    <div className="navbar">
      <img src={logo} alt="logo"/>
      <ul className= "nav-menu">
        <li>Home</li>
        <li>About Me</li>
        <li>Projects</li>
        <li>Portfolio</li>
        <li>Contact</li>
      </ul>
      <div className="nav-connect">Connect with me</div>
    </div>
  )
}

export default Navbar
