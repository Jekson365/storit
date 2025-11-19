import { useState } from "react"
import API from "../../../Axios"

export const useCurrentImage = () => {
    const [currentImageLoading,setCurrentImageLoading] = useState(true)
    const [currentImage,setCurrentImage] = useState()

    const getCurrentImage = async (id) => {
        try {
            await API.post("/image/current_image",id)
                .then((res) => {
                    setCurrentImage(res.data)
                    setCurrentImageLoading(false)
                }) 
        }
        catch(err) {
            setCurrentImageLoading(false)
            throw err;
        }
    }

    return {currentImageLoading,currentImage,getCurrentImage}
}