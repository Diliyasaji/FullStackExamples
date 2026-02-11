import React from 'react'
import './Projects.css'
import  projects_data  from '../../../assets/projects_data.js'

const Projects = () => {
  return (
    <div className = "projects">
      <div className="projects-title">
        <h1>My Projects</h1> 
      </div>
      <div className="projects-container">
        {projects_data.map((project,index)=>{
            return <div key={index} className='projects-format'>
                <h3>{project.s_no}</h3>
                <h2>{project.title}</h2>
                <p>{project.description}</p>
                <div className="projects-readmore">
                    <p>ReadMore</p>
                    <p>➔</p>
                </div>
            </div>
        })}
      </div>
    </div>
  )
}

export default Projects
