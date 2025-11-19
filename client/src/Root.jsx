import React from 'react'
import { NavLink, Outlet } from 'react-router-dom'

function Root() {
  return (
      <div>
      <header>
        <nav>
        </nav>
      </header>
      <main>
        <div className="cover">
          <Outlet />  
        </div>
      </main>
    </div>
  )
}

export default Root
